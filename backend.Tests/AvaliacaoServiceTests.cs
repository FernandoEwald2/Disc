using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Services;

namespace Disc.Tests;

public class AvaliacaoServiceTests
{
    internal static ResponderRequest RespostasPerfilC(Disc.Api.Context.AppDbContext db) => new()
    {
        Consentimento = true,
        Respostas = db.DiscQuestoes.Select(q => q.Id).ToList().Select(id => new RespostaItem
        {
            QuestaoId = id,
            MaisAlternativaId = db.DiscAlternativas.First(a => a.QuestaoId == id && a.Fator == "C").Id,
            MenosAlternativaId = db.DiscAlternativas.First(a => a.QuestaoId == id && a.Fator == "I").Id,
        }).ToList(),
    };

    [Fact]
    public async Task Fluxo_completo_gera_link_responde_e_calcula_resultado()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = TestHelper.AvaliacaoService(db);

        var avaliacao = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");
        Assert.Equal(StatusAvaliacao.Pendente, avaliacao.Status);
        Assert.Equal(48, avaliacao.Token.Length);

        var questionario = await service.ObterQuestionarioAsync(avaliacao.Token);
        Assert.Equal("Ana", questionario.NomeColaborador);
        Assert.Equal(24, questionario.Questoes.Count);

        await service.ResponderAsync(avaliacao.Token, RespostasPerfilC(db));

        var detalhe = await service.ObterDetalheAsync(avaliacao.Id);
        Assert.Equal(StatusAvaliacao.Concluida, detalhe.Avaliacao.Status);
        Assert.Equal("C", detalhe.Resultado!.Perfil);
        Assert.Equal(100, detalhe.Resultado.Fatores.Single(f => f.Fator == "C").Percentual);
        Assert.Equal(24, db.AvaliacaoRespostas.Count());
    }

    [Fact]
    public async Task Nao_permite_responder_duas_vezes()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = TestHelper.AvaliacaoService(db);
        var avaliacao = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");
        await service.ResponderAsync(avaliacao.Token, RespostasPerfilC(db));

        var erro = await Assert.ThrowsAsync<RegraNegocioException>(() => service.ResponderAsync(avaliacao.Token, RespostasPerfilC(db)));
        Assert.Contains("já foi respondida", erro.Message);
    }

    [Fact]
    public async Task Nao_permite_duas_avaliacoes_pendentes_para_o_mesmo_colaborador()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = TestHelper.AvaliacaoService(db);
        await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");

        await Assert.ThrowsAsync<RegraNegocioException>(() => service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh"));
    }

    [Fact]
    public async Task Link_expirado_nao_pode_ser_respondido_e_aparece_como_expirada()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var relogio = new RelogioFixo(DateTimeOffset.UtcNow);
        var service = TestHelper.AvaliacaoService(db, relogio);
        var avaliacao = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id, DiasValidade = 2 }, "rh");

        relogio.Agora = relogio.Agora.AddDays(3);

        await Assert.ThrowsAsync<RegraNegocioException>(() => service.ObterQuestionarioAsync(avaliacao.Token));
        var lista = await service.ListarAsync(new AvaliacaoFiltro { Status = StatusAvaliacao.Expirada });
        Assert.Single(lista.Items);
        Assert.Equal(StatusAvaliacao.Expirada, lista.Items[0].Status);
    }

    [Fact]
    public async Task Avaliacao_cancelada_invalida_o_link()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = TestHelper.AvaliacaoService(db);
        var avaliacao = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");

        await service.CancelarAsync(avaliacao.Id);

        await Assert.ThrowsAsync<RegraNegocioException>(() => service.ObterQuestionarioAsync(avaliacao.Token));
    }

    [Fact]
    public async Task Token_inexistente_retorna_nao_encontrado()
    {
        using var db = TestHelper.NovoContexto();
        await Assert.ThrowsAsync<NaoEncontradoException>(() => TestHelper.AvaliacaoService(db).ObterQuestionarioAsync("nao-existe"));
    }

    [Fact]
    public async Task Colaborador_inativo_nao_recebe_avaliacao()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        colaborador.Ativo = false;
        db.SaveChanges();

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            TestHelper.AvaliacaoService(db).CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh"));
    }
}
