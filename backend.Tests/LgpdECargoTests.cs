using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Repositories;
using Disc.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Disc.Tests;

public class LgpdTests
{
    private static LgpdService Lgpd(Disc.Api.Context.AppDbContext db, TimeProvider relogio, int meses = 24) =>
        new(new ColaboradorRepository(db),
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Lgpd:MesesRetencao"] = meses.ToString() }).Build(),
            relogio);

    [Fact]
    public async Task Responder_sem_aceitar_o_termo_e_recusado()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = TestHelper.AvaliacaoService(db);
        var avaliacao = await service.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");

        var respostas = AvaliacaoServiceTests.RespostasPerfilC(db);
        respostas.Consentimento = false;
        var erro = await Assert.ThrowsAsync<RegraNegocioException>(() => service.ResponderAsync(avaliacao.Token, respostas));
        Assert.Contains("termo", erro.Message);

        await service.ResponderAsync(avaliacao.Token, AvaliacaoServiceTests.RespostasPerfilC(db));
        Assert.NotNull((await service.ObterDetalheAsync(avaliacao.Id)).Avaliacao.ConsentimentoEm);
    }

    [Fact]
    public async Task Anonimizar_apaga_dados_pessoais_e_respostas_mas_mantem_o_perfil()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        colaborador.Cpf = "52998224725";
        colaborador.Telefone = "11999990000";
        db.SaveChanges();
        var avaliacoes = TestHelper.AvaliacaoService(db);
        var avaliacao = await avaliacoes.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");
        await avaliacoes.ResponderAsync(avaliacao.Token, AvaliacaoServiceTests.RespostasPerfilC(db));
        var pendente = await avaliacoes.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");

        // Pessoa ativa é recusada e nada muda
        await Assert.ThrowsAsync<RegraNegocioException>(() => Lgpd(db, TimeProvider.System).AnonimizarAsync(colaborador.Id));
        db.ChangeTracker.Clear();
        colaborador = db.Colaboradores.Single();
        Assert.Equal("Ana Lima", colaborador.Nome);
        Assert.Null(colaborador.AnonimizadoEm);

        colaborador.Ativo = false;
        db.SaveChanges();
        await Lgpd(db, TimeProvider.System).AnonimizarAsync(colaborador.Id);

        db.ChangeTracker.Clear();
        var c = db.Colaboradores.Include(x => x.Avaliacoes).Single();
        Assert.Equal(LgpdService.NomeAnonimizado, c.Nome);
        Assert.Equal(LgpdService.EmailAnonimizado, c.Email);
        Assert.Null(c.Cpf);
        Assert.Null(c.Telefone);
        Assert.False(c.Ativo);
        Assert.NotNull(c.AnonimizadoEm);
        Assert.Equal(0, db.AvaliacaoRespostas.Count());
        Assert.Equal("C", c.Avaliacoes.Single(a => a.Id == avaliacao.Id).Perfil);
        Assert.Equal(StatusAvaliacao.Cancelada, c.Avaliacoes.Single(a => a.Id == pendente.Id).Status);

        await Assert.ThrowsAsync<RegraNegocioException>(() => Lgpd(db, TimeProvider.System).AnonimizarAsync(colaborador.Id));
    }

    [Fact]
    public async Task Retencao_anonimiza_so_inativos_alem_do_prazo()
    {
        using var db = TestHelper.NovoContexto();
        var relogio = new RelogioFixo(new DateTimeOffset(2026, 12, 1, 12, 0, 0, TimeSpan.Zero));
        var (empresa, _, ativo) = TestHelper.CriarColaborador(db);
        var antigo = new Colaborador { Nome = "Bruno Antigo", Email = "b@t.com", Empresa = empresa, Ativo = false, InativadoEm = new DateTime(2024, 6, 1, 0, 0, 0, DateTimeKind.Utc) };
        var recente = new Colaborador { Nome = "Carla Recente", Email = "c@t.com", Empresa = empresa, Ativo = false, InativadoEm = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) };
        db.AddRange(antigo, recente);
        db.SaveChanges();

        Assert.Equal(1, await Lgpd(db, relogio).AplicarRetencaoAsync());
        Assert.Equal(0, await Lgpd(db, relogio).AplicarRetencaoAsync());
        Assert.Equal(0, await Lgpd(db, relogio, meses: 0).AplicarRetencaoAsync());

        db.ChangeTracker.Clear();
        Assert.NotNull(db.Colaboradores.Single(c => c.Id == antigo.Id).AnonimizadoEm);
        Assert.Null(db.Colaboradores.Single(c => c.Id == recente.Id).AnonimizadoEm);
        Assert.Equal("Ana Lima", db.Colaboradores.Single(c => c.Id == ativo.Id).Nome);
    }

    [Fact]
    public async Task Inativar_marca_a_data_e_anonimizado_nao_volta()
    {
        using var db = TestHelper.NovoContexto();
        var (_, _, colaborador) = TestHelper.CriarColaborador(db);
        var service = new ColaboradorService(new ColaboradorRepository(db), new EmpresaRepository(db), new DepartamentoRepository(db), TimeProvider.System);

        await service.AlterarStatusAsync(colaborador.Id, false);
        Assert.NotNull(db.Colaboradores.Single().InativadoEm);
        await service.AlterarStatusAsync(colaborador.Id, true);
        Assert.Null(db.Colaboradores.Single().InativadoEm);

        await service.AlterarStatusAsync(colaborador.Id, false);
        await Lgpd(db, TimeProvider.System).AnonimizarAsync(colaborador.Id);
        await Assert.ThrowsAsync<RegraNegocioException>(() => service.AlterarStatusAsync(colaborador.Id, true));
    }
}

public class CargoTests
{
    private static CargoService Service(Disc.Api.Context.AppDbContext db) =>
        new(new CargoRepository(db), new EmpresaRepository(db), new AvaliacaoRepository(db), new DiscRepository(db));

    private static int Aderencia(int[] real, int[] ideal) =>
        DiscCalculadora.Aderencia(new PercentuaisDisc(real[0], real[1], real[2], real[3]), new PercentuaisDisc(ideal[0], ideal[1], ideal[2], ideal[3]));

    // Os 4 modelos de cargo oferecidos na tela: liderança, vendas, atendimento e análise
    [Theory]
    [InlineData(85, 60, 35, 45)]
    [InlineData(60, 85, 40, 30)]
    [InlineData(30, 60, 85, 50)]
    [InlineData(35, 30, 55, 90)]
    public void Aderencia_vai_de_100_igual_a_50_sem_traco_marcante_e_0_oposto(int d, int i, int s, int c)
    {
        int[] ideal = [d, i, s, c];
        Assert.Equal(100, Aderencia(ideal, ideal));
        Assert.Equal(50, Aderencia([50, 50, 50, 50], ideal));
        Assert.Equal(0, Aderencia([100 - d, 100 - i, 100 - s, 100 - c], ideal));
    }

    [Fact]
    public void Aderencia_separa_quem_tem_o_perfil_do_cargo_de_quem_nao_tem()
    {
        int[] analise = [35, 30, 55, 90], conforme = [40, 35, 55, 70], influente = [55, 70, 45, 30];
        Assert.Equal(79, Aderencia(conforme, analise));
        Assert.Equal(20, Aderencia(influente, analise));
    }

    [Fact]
    public void Aderencia_a_cargo_neutro_favorece_o_equilibrado_sem_zerar_os_demais()
    {
        int[] neutro = [50, 50, 50, 50];
        Assert.Equal(100, Aderencia(neutro, neutro));
        Assert.Equal(69, Aderencia([40, 35, 55, 70], neutro));
    }

    [Theory]
    [InlineData(90, 30, 20, 40, "D")]
    [InlineData(80, 70, 20, 40, "DI")]
    [InlineData(30, 40, 85, 80, "SC")]
    [InlineData(50, 50, 50, 50, "EQ")]
    public void Perfil_ideal_do_cargo(int d, int i, int s, int c, string esperado) =>
        Assert.Equal(esperado, DiscCalculadora.PerfilIdeal(new PercentuaisDisc(d, i, s, c)));

    [Fact]
    public async Task Ranking_ordena_pela_aderencia_e_detalhe_lista_os_cargos()
    {
        using var db = TestHelper.NovoContexto();
        var (empresa, _, colaborador) = TestHelper.CriarColaborador(db);
        var avaliacoes = TestHelper.AvaliacaoService(db);
        var avaliacao = await avaliacoes.CriarAsync(new AvaliacaoCriarRequest { ColaboradorId = colaborador.Id }, "rh");
        await avaliacoes.ResponderAsync(avaliacao.Token, AvaliacaoServiceTests.RespostasPerfilC(db)); // C = 100, I = 0

        var service = Service(db);
        var analista = await service.CriarAsync(new CargoRequest { Nome = "Analista de qualidade", IdealD = 50, IdealI = 0, IdealS = 50, IdealC = 100 });
        var vendedor = await service.CriarAsync(new CargoRequest { Nome = "Vendedor", EmpresaId = empresa.Id, IdealD = 70, IdealI = 100, IdealS = 30, IdealC = 20 });
        await Assert.ThrowsAsync<RegraNegocioException>(() => service.CriarAsync(new CargoRequest { Nome = "vendedor", EmpresaId = empresa.Id, IdealD = 10 }));
        await Assert.ThrowsAsync<RegraNegocioException>(() => service.CriarAsync(new CargoRequest { Nome = "Vazio" }));

        var ranking = await service.RankingAsync(analista.Id, new RankingFiltro());
        var item = Assert.Single(ranking.Itens);
        Assert.Equal(100, item.Aderencia);
        Assert.Equal("C", analista.PerfilIdeal);

        var aderencias = await service.AderenciaDaAvaliacaoAsync(avaliacao.Id);
        Assert.Equal([analista.Id, vendedor.Id], aderencias.Select(a => a.CargoId));
        Assert.True(aderencias[0].Aderencia > aderencias[1].Aderencia);
    }
}
