using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Channels;

namespace Disc.Api.Services;

public record MensagemEmail(string Para, string NomePara, string Assunto, string Html, string Texto);

public interface IEnvioEmail
{
    /// <summary>Falso quando o SMTP não foi configurado: o sistema funciona, mas sem enviar e-mails.</summary>
    bool Ativo { get; }

    Task EnviarAsync(MensagemEmail mensagem, CancellationToken cancellationToken = default);
}

/// <summary>Envio por SMTP (STARTTLS na porta 587). Sem usuário, usa o relay liberado pelo IP do servidor.</summary>
public class EnvioEmailSmtp(IConfiguration configuration) : IEnvioEmail
{
    private static readonly TimeSpan TempoMaximo = TimeSpan.FromSeconds(20);

    public bool Ativo => new[] { "Email:SmtpHost", "Email:Remetente", "App:Url" }.All(c => !string.IsNullOrWhiteSpace(configuration[c]));

    public async Task EnviarAsync(MensagemEmail mensagem, CancellationToken cancellationToken = default)
    {
        if (!Ativo) throw new InvalidOperationException("O envio de e-mail não está configurado.");

        using var smtp = new SmtpClient(configuration["Email:SmtpHost"], configuration.GetValue("Email:SmtpPorta", 587))
        {
            EnableSsl = configuration.GetValue("Email:SmtpTls", true),
        };
        if (configuration["Email:SmtpUsuario"] is { Length: > 0 } usuario)
            smtp.Credentials = new NetworkCredential(usuario, configuration["Email:SmtpSenha"]);

        using var mail = new MailMessage
        {
            From = new MailAddress(configuration["Email:Remetente"]!, configuration["Email:NomeRemetente"] is { Length: > 0 } nome ? nome : "DISC RH", Encoding.UTF8),
            Subject = mensagem.Assunto.ReplaceLineEndings(" "),
            SubjectEncoding = Encoding.UTF8,
            Body = mensagem.Texto,
            BodyEncoding = Encoding.UTF8,
        };
        mail.To.Add(new MailAddress(mensagem.Para, mensagem.NomePara.ReplaceLineEndings(" "), Encoding.UTF8));
        mail.Headers.Add("Message-ID", $"<{Guid.NewGuid():N}@{mail.From.Host}>"); // o SmtpClient não cria, e a falta dele pesa no filtro de spam
        mail.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(mensagem.Html, Encoding.UTF8, MediaTypeNames.Text.Html));

        // O Timeout do SmtpClient não vale para o envio assíncrono
        using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limite.CancelAfter(TempoMaximo);
        await smtp.SendMailAsync(mail, limite.Token);
    }
}

/// <summary>
/// Fila em memória para e-mails enviados depois da resposta. Usada na recuperação de senha: o tempo de resposta
/// não pode revelar se a conta existe.
/// </summary>
public class FilaEmail
{
    private readonly Channel<MensagemEmail> _canal = Channel.CreateBounded<MensagemEmail>(
        new BoundedChannelOptions(200) { FullMode = BoundedChannelFullMode.DropWrite });

    public void Adicionar(MensagemEmail mensagem) => _canal.Writer.TryWrite(mensagem);

    public IAsyncEnumerable<MensagemEmail> LerAsync(CancellationToken cancellationToken) => _canal.Reader.ReadAllAsync(cancellationToken);

    /// <summary>Retira uma mensagem sem esperar (testes).</summary>
    public bool TentarLer(out MensagemEmail? mensagem) => _canal.Reader.TryRead(out mensagem);
}

public class FilaEmailWorker(FilaEmail fila, IEnvioEmail envio, ILogger<FilaEmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var mensagem in fila.LerAsync(stoppingToken))
            {
                try
                {
                    await envio.EnviarAsync(mensagem, stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Falha ao enviar o e-mail \"{Assunto}\".", mensagem.Assunto);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // API encerrando
        }
    }
}

/// <summary>Textos dos e-mails. Os links usam sempre o endereço configurado (App:Url), nunca o da requisição.</summary>
public class ModelosEmail(IConfiguration configuration)
{
    private string Url => (configuration["App:Url"] ?? "").TrimEnd('/');

    public MensagemEmail Convite(Entities.Avaliacao a) => Avaliacao(a,
        $"{a.Colaborador.Empresa.Nome}: avaliação de perfil comportamental",
        $"A {a.Colaborador.Empresa.Nome} convidou você a responder uma avaliação de perfil comportamental (DISC). Leva cerca de 10 minutos, pode ser feita pelo celular e não há respostas certas ou erradas.");

    public MensagemEmail Lembrete(Entities.Avaliacao a) => Avaliacao(a,
        $"Lembrete: sua avaliação vence em {Data(a.ExpiraEm)}",
        $"A avaliação de perfil comportamental enviada pela {a.Colaborador.Empresa.Nome} ainda não foi respondida. Leva cerca de 10 minutos.");

    public MensagemEmail RecuperarSenha(Entities.Usuario u, string token, int minutos) => Montar(u.Email, u.Nome,
        "DISC RH: criar nova senha",
        "Recebemos um pedido para criar uma nova senha para o seu usuário no DISC RH.",
        "Criar nova senha", $"{Url}/redefinir-senha#{token}", // no fragmento (#) o código não vai para os logs do servidor
        $"O link vale por {minutos} minutos e só pode ser usado uma vez. Se não foi você que pediu, ignore este e-mail: a senha atual continua valendo.");

    public MensagemEmail SenhaAlterada(Entities.Usuario u) => Montar(u.Email, u.Nome,
        "DISC RH: sua senha foi alterada",
        "A senha do seu usuário no DISC RH acabou de ser alterada pelo link de recuperação.",
        "Abrir o DISC RH", $"{Url}/login",
        "Se não foi você, peça uma nova senha na tela de login e avise o administrador do sistema.");

    private MensagemEmail Avaliacao(Entities.Avaliacao a, string assunto, string texto) => Montar(
        a.Colaborador.Email, a.Colaborador.Nome, assunto, texto, "Responder a avaliação", $"{Url}/responder/{a.Token}",
        $"O link é pessoal e vale até {Data(a.ExpiraEm)}. Em caso de dúvida, procure o RH da empresa.");

    private static string Data(DateTime utc) => utc.ToLocalTime().ToString("dd/MM/yyyy");

    private static MensagemEmail Montar(string para, string nome, string assunto, string texto, string botao, string link, string rodape)
    {
        var saudacao = $"Olá, {nome.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0]}!";
        static string H(string s) => WebUtility.HtmlEncode(s);
        var html = $"""
            <!DOCTYPE html><html lang="pt-BR"><body style="margin:0;padding:24px;background:#f3f5f8;font-family:Segoe UI,Arial,sans-serif;color:#212529">
            <div style="max-width:520px;margin:0 auto;background:#fff;border-radius:8px;padding:28px">
            <p style="margin:0 0 16px;font-size:18px;font-weight:600;color:#1f3a5f">DISC RH</p>
            <p>{H(saudacao)}</p><p>{H(texto)}</p>
            <p style="margin:24px 0"><a href="{H(link)}" style="background:#1f3a5f;color:#fff;text-decoration:none;padding:12px 20px;border-radius:8px;display:inline-block">{H(botao)}</a></p>
            <p style="font-size:13px;color:#5c6b7a">Se o botão não abrir, copie este endereço no navegador:<br><span style="word-break:break-all">{H(link)}</span></p>
            <p style="font-size:13px;color:#5c6b7a">{H(rodape)}</p>
            </div></body></html>
            """;
        return new MensagemEmail(para, nome, assunto, html, $"{saudacao}\n\n{texto}\n\n{botao}: {link}\n\n{rodape}\n");
    }
}
