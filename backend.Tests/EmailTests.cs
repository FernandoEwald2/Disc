using System.Text.RegularExpressions;
using Disc.Api.Context;
using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;
using Disc.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Disc.Tests;

public class EmailTests
{
    /// <summary>Meio-dia no horário local da máquina, dentro da janela de envio dos lembretes.</summary>
    private static RelogioFixo MeioDia() => new(new DateTimeOffset(new DateTime(2026, 12, 1, 12, 0, 0, DateTimeKind.Local)).ToUniversalTime());

    private static LembreteService Lembretes(AppDbContext db, IEnvioEmail envio, TimeProvider relogio) =>
        new(new AvaliacaoRepository(db), envio, new ModelosEmail(TestHelper.Config()), TestHelper.Config(), relogio, NullLogger<LembreteService>.Instance);

    [Fact]
    public async Task Convite_sai_ao_criar_com_o_link_do_endereco_configurado()
    {
        using var db = TestHelper.NovoContexto();
        var (empresa, _, colaborador) = TestHelper.CriarColaborador(db);
        empresa.Nome = "Silva & <Filhos>";
        db.SaveChanges();
        var envio = new EnvioFalso();

        var a = await TestHelper.AvaliacaoService(db, envio: envio).CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id, EnviarEmail = true }, "rh");

        Assert.NotNull(a.ConviteEnviadoEm);
        var mensagem = Assert.Single(envio.Enviados);
        Assert.Equal("ana@teste.com", mensagem.Para);
        Assert.Contains($"https://disc.exemplo.com/responder/{a.Token}", mensagem.Texto);
        Assert.Contains("Silva &amp; &lt;Filhos&gt;", mensagem.Html);
    }

    [Fact]
    public async Task Falha_no_envio_nao_perde_a_avaliacao_e_permite_reenviar()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var envio = new EnvioFalso { Falhar = true };
        var service = TestHelper.AvaliacaoService(db, envio: envio);

        var a = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id, EnviarEmail = true }, "rh");
        Assert.Null(a.ConviteEnviadoEm);
        await Assert.ThrowsAsync<RegraNegocioException>(() => service.EnviarConviteAsync(a.Id));

        envio.Falhar = false;
        Assert.NotNull((await service.EnviarConviteAsync(a.Id)).ConviteEnviadoEm);

        await service.CancelarAsync(a.Id);
        await Assert.ThrowsAsync<RegraNegocioException>(() => service.EnviarConviteAsync(a.Id));
    }

    [Fact]
    public async Task Lembrete_sai_uma_vez_perto_do_vencimento()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var relogio = MeioDia();
        var envio = new EnvioFalso();
        await TestHelper.AvaliacaoService(db, relogio, envio).CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id, EnviarEmail = true }, "rh"); // 7 dias

        Assert.Equal(0, await Lembretes(db, envio, relogio).EnviarPendentesAsync());

        relogio.Agora = relogio.Agora.AddDays(5);
        var deMadrugada = new RelogioFixo(relogio.Agora.AddHours(9)); // 21h
        Assert.Equal(0, await Lembretes(db, envio, deMadrugada).EnviarPendentesAsync());
        Assert.Equal(0, await Lembretes(db, new EnvioFalso { Falhar = true }, relogio).EnviarPendentesAsync());
        Assert.Equal(1, await Lembretes(db, envio, relogio).EnviarPendentesAsync());
        Assert.Equal(0, await Lembretes(db, envio, relogio).EnviarPendentesAsync());
        Assert.StartsWith("Lembrete", envio.Enviados[^1].Assunto);
    }

    [Fact]
    public async Task Sem_convite_por_email_nao_ha_lembrete()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var relogio = MeioDia();
        var envio = new EnvioFalso();
        await TestHelper.AvaliacaoService(db, relogio, envio).CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");
        relogio.Agora = relogio.Agora.AddDays(6);
        Assert.Equal(0, await Lembretes(db, envio, relogio).EnviarPendentesAsync());
        Assert.Empty(envio.Enviados);
    }

    private static (AuthService Auth, FilaEmail Fila, RelogioFixo Relogio) MontarAuth(AppDbContext db, bool emailAtivo = true)
    {
        db.Usuarios.Add(new Usuario { Nome = "Maria Silva", Login = "maria", Email = "maria@teste.com", SenhaHash = SenhaHelper.Gerar("Senha123") });
        db.SaveChanges();
        var (fila, relogio) = (new FilaEmail(), MeioDia());
        return (new AuthService(new UsuarioRepository(db), new JwtTokenService(TestHelper.Config()), new EnvioFalso { Ativo = emailAtivo },
            new ModelosEmail(TestHelper.Config()), fila, relogio), fila, relogio);
    }

    private static string LerToken(FilaEmail fila)
    {
        Assert.True(fila.TentarLer(out var mensagem));
        return Regex.Match(mensagem!.Texto, @"https://disc\.exemplo\.com/redefinir-senha#([0-9a-f]{64})").Groups[1].Value;
    }

    [Fact]
    public async Task Recuperacao_troca_a_senha_com_link_de_uso_unico()
    {
        using var db = TestHelper.NovoContexto();
        var (auth, fila, _) = MontarAuth(db);
        await auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = " MARIA@teste.com " });
        var token = LerToken(fila);
        Assert.DoesNotContain(token, db.Usuarios.Single().RecuperacaoHash!, StringComparison.OrdinalIgnoreCase);

        await Assert.ThrowsAsync<RegraNegocioException>(() => auth.RedefinirSenhaAsync(new RedefinirSenhaRequest { Token = token, NovaSenha = "somenteletras" }));
        await auth.RedefinirSenhaAsync(new RedefinirSenhaRequest { Token = token, NovaSenha = "Nova12345" });

        Assert.NotNull(await auth.LoginAsync(new LoginRequest { Login = "maria", Senha = "Nova12345" }));
        Assert.Null(await auth.LoginAsync(new LoginRequest { Login = "maria", Senha = "Senha123" }));
        Assert.True(fila.TentarLer(out var aviso));
        Assert.Contains("alterada", aviso!.Assunto);
        await Assert.ThrowsAsync<RegraNegocioException>(() => auth.RedefinirSenhaAsync(new RedefinirSenhaRequest { Token = token, NovaSenha = "Outra12345" }));
    }

    [Fact]
    public async Task Link_vencido_pedido_repetido_e_conta_inexistente()
    {
        using var db = TestHelper.NovoContexto();
        var (auth, fila, relogio) = MontarAuth(db);

        await auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = "ninguem" });
        Assert.False(fila.TentarLer(out _));

        await auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = "maria" });
        var token = LerToken(fila);
        await auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = "maria" });
        Assert.False(fila.TentarLer(out _)); // menos de 2 minutos depois

        relogio.Agora = relogio.Agora.AddMinutes(31);
        await Assert.ThrowsAsync<RegraNegocioException>(() => auth.RedefinirSenhaAsync(new RedefinirSenhaRequest { Token = token, NovaSenha = "Nova12345" }));
    }

    [Fact]
    public async Task Sem_smtp_ou_com_usuario_inativo_nada_e_enviado()
    {
        using var db = TestHelper.NovoContexto();
        var (auth, fila, _) = MontarAuth(db, emailAtivo: false);
        await Assert.ThrowsAsync<RegraNegocioException>(() => auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = "maria" }));

        using var db2 = TestHelper.NovoContexto();
        (auth, fila, _) = MontarAuth(db2);
        db2.Usuarios.Single().Ativo = false;
        db2.SaveChanges();
        await auth.RecuperarSenhaAsync(new RecuperarSenhaRequest { LoginOuEmail = "maria" });
        Assert.False(fila.TentarLer(out _));
    }
}
