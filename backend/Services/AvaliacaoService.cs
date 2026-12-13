using System.Security.Cryptography;
using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class AvaliacaoService(
    AvaliacaoRepository avaliacoes,
    ColaboradorRepository colaboradores,
    DiscRepository disc,
    IConfiguration configuration,
    TimeProvider relogio,
    IEnvioEmail envio,
    ModelosEmail modelos,
    ILogger<AvaliacaoService> logger)
{
    private DateTime Agora => relogio.GetUtcNow().UtcDateTime;

    public async Task<PagedResponse<AvaliacaoResponse>> ListarAsync(AvaliacaoFiltro filtro)
    {
        var (itens, total) = await avaliacoes.ListarAsync(filtro, Agora);
        return new PagedResponse<AvaliacaoResponse> { Items = itens.Select(Mapear).ToList(), Page = filtro.Page, PageSize = filtro.PageSize, TotalItems = total };
    }

    public async Task<AvaliacaoDetalheResponse> ObterDetalheAsync(Guid id)
    {
        var avaliacao = await avaliacoes.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Avaliação não encontrada.");
        ResultadoDisc? resultado = null;
        if (avaliacao.Status == StatusAvaliacao.Concluida)
            resultado = DiscCalculadora.Interpretar(avaliacao, (await disc.ListarQuestoesAsync()).Count);
        return new AvaliacaoDetalheResponse(Mapear(avaliacao), resultado);
    }

    public async Task<AvaliacaoResponse> CriarAsync(AvaliacaoCriarRequest request, string criadoPor)
    {
        var colaborador = await colaboradores.ObterPorIdAsync(request.ColaboradorId!.Value)
                          ?? throw new RegraNegocioException("Colaborador não encontrado.");
        if (!colaborador.Ativo) throw new RegraNegocioException("Colaborador inativo.");
        if (await avaliacoes.ExistePendenteAsync(colaborador.Id, Agora))
            throw new RegraNegocioException("Este colaborador já possui uma avaliação pendente. Cancele-a ou aguarde a resposta.");

        var dias = request.DiasValidade ?? configuration.GetValue("Avaliacao:DiasValidadePadrao", 7);
        var avaliacao = new Avaliacao
        {
            Colaborador = colaborador,
            ColaboradorId = colaborador.Id,
            Token = Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant(),
            ExpiraEm = Agora.AddDays(dias),
            CriadoPor = criadoPor,
            CriadoEm = Agora,
        };
        avaliacoes.Adicionar(avaliacao);
        await avaliacoes.SalvarAsync();
        if (request.EnviarEmail && envio.Ativo) await TentarConvidarAsync(avaliacao);
        return Mapear(avaliacao);
    }

    /// <summary>Envia (ou reenvia) o convite de uma avaliação pendente por e-mail.</summary>
    public async Task<AvaliacaoResponse> EnviarConviteAsync(Guid id)
    {
        if (!envio.Ativo) throw new RegraNegocioException("O envio de e-mail não está configurado neste sistema.");
        var avaliacao = await avaliacoes.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Avaliação não encontrada.");
        if (avaliacao.Status != StatusAvaliacao.Pendente || avaliacao.ExpiraEm < Agora)
            throw new RegraNegocioException("Só é possível enviar o convite de avaliações pendentes e dentro do prazo.");
        if (!await TentarConvidarAsync(avaliacao))
            throw new RegraNegocioException("Não foi possível enviar o e-mail. Confira o endereço do colaborador ou envie o link por outro meio.");
        return Mapear(avaliacao);
    }

    private async Task<bool> TentarConvidarAsync(Avaliacao avaliacao)
    {
        try
        {
            await envio.EnviarAsync(modelos.Convite(avaliacao));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falha ao enviar o convite da avaliação {Id}.", avaliacao.Id);
            return false;
        }
        avaliacao.ConviteEnviadoEm = Agora;
        await avaliacoes.SalvarAsync();
        return true;
    }

    public async Task CancelarAsync(Guid id)
    {
        var avaliacao = await avaliacoes.ObterPorIdAsync(id) ?? throw new NaoEncontradoException("Avaliação não encontrada.");
        if (avaliacao.Status != StatusAvaliacao.Pendente) throw new RegraNegocioException("Só é possível cancelar avaliações pendentes.");
        avaliacao.Status = StatusAvaliacao.Cancelada;
        avaliacao.Ativo = false;
        await avaliacoes.SalvarAsync();
    }

    // ---------- Questionário público (por token) ----------

    public async Task<QuestionarioResponse> ObterQuestionarioAsync(string token)
    {
        var avaliacao = await ObterPendentePorTokenAsync(token);
        var questoes = await disc.ListarQuestoesAsync();
        return new QuestionarioResponse(
            avaliacao.Colaborador.Nome.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0],
            avaliacao.Colaborador.Empresa.Nome,
            avaliacao.ExpiraEm,
            Math.Max(0, configuration.GetValue("Lgpd:MesesRetencao", 24)),
            questoes.Select(q => new QuestaoPublica(q.Id, q.Ordem,
                q.Alternativas.OrderBy(a => a.Ordem).Select(a => new AlternativaPublica(a.Id, a.Texto)).ToList())).ToList());
    }

    public async Task ResponderAsync(string token, ResponderRequest request)
    {
        var avaliacao = await ObterPendentePorTokenAsync(token);
        if (!request.Consentimento)
            throw new RegraNegocioException("Para enviar as respostas é preciso aceitar o termo de consentimento.");
        var questoes = await disc.ListarQuestoesAsync();
        var pontos = DiscCalculadora.Calcular(questoes, request.Respostas);

        foreach (var r in request.Respostas)
            avaliacao.Respostas.Add(new AvaliacaoResposta
            {
                AvaliacaoId = avaliacao.Id, QuestaoId = r.QuestaoId,
                MaisAlternativaId = r.MaisAlternativaId, MenosAlternativaId = r.MenosAlternativaId,
            });

        avaliacao.PontosD = pontos["D"];
        avaliacao.PontosI = pontos["I"];
        avaliacao.PontosS = pontos["S"];
        avaliacao.PontosC = pontos["C"];
        avaliacao.Perfil = DiscCalculadora.DefinirPerfil(pontos);
        avaliacao.Status = StatusAvaliacao.Concluida;
        avaliacao.ConcluidaEm = Agora;
        avaliacao.ConsentimentoEm = Agora;
        await avaliacoes.SalvarAsync();
    }

    private async Task<Avaliacao> ObterPendentePorTokenAsync(string token)
    {
        var avaliacao = await avaliacoes.ObterPorTokenAsync(token) ?? throw new NaoEncontradoException("Link de avaliação inválido.");
        if (avaliacao.Status == StatusAvaliacao.Concluida) throw new RegraNegocioException("Esta avaliação já foi respondida. Obrigado!");
        if (avaliacao.Status == StatusAvaliacao.Cancelada) throw new RegraNegocioException("Esta avaliação foi cancelada.");
        if (avaliacao.ExpiraEm < Agora) throw new RegraNegocioException("O prazo para responder esta avaliação expirou. Procure o RH.");
        return avaliacao;
    }

    private AvaliacaoResponse Mapear(Avaliacao a)
    {
        var status = a.Status == StatusAvaliacao.Pendente && a.ExpiraEm < Agora ? StatusAvaliacao.Expirada : a.Status;
        return new AvaliacaoResponse(a.Id, a.ColaboradorId, a.Colaborador.Nome, a.Colaborador.Email,
            a.Colaborador.Empresa.Nome, a.Colaborador.Departamento?.Nome, a.Colaborador.Cargo, status, a.Token,
            a.CriadoEm, a.ExpiraEm, a.ConcluidaEm, a.Perfil, a.ConsentimentoEm, a.ConviteEnviadoEm, a.LembreteEnviadoEm);
    }
}
