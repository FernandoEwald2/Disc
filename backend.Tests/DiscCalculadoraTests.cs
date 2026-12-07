using Disc.Api.Configurations;
using Disc.Api.Entities;
using Disc.Api.Models;
using Disc.Api.Services;

namespace Disc.Tests;

public class DiscCalculadoraTests
{
    private static readonly List<DiscQuestao> Questoes = DiscQuestaoConfiguration.Alternativas()
        .GroupBy(a => a.QuestaoId)
        .Select(g => new DiscQuestao { Id = g.Key, Ordem = g.Key, Alternativas = g.ToList() })
        .ToList();

    /// <summary>Responde todos os grupos escolhendo "mais" e "menos" pelos fatores informados.</summary>
    private static List<RespostaItem> Responder(Func<int, string> mais, Func<int, string> menos) =>
        Questoes.Select(q => new RespostaItem
        {
            QuestaoId = q.Id,
            MaisAlternativaId = q.Alternativas.First(a => a.Fator == mais(q.Id)).Id,
            MenosAlternativaId = q.Alternativas.First(a => a.Fator == menos(q.Id)).Id,
        }).ToList();

    [Fact]
    public void Questionario_tem_24_grupos_com_um_fator_de_cada()
    {
        Assert.Equal(24, Questoes.Count);
        Assert.All(Questoes, q => Assert.Equal(["C", "D", "I", "S"], q.Alternativas.Select(a => a.Fator).Order()));
        Assert.All(Questoes, q => Assert.Equal([1, 2, 3, 4], q.Alternativas.Select(a => a.Ordem).Order()));
    }

    [Fact]
    public void Sempre_D_mais_e_S_menos_gera_perfil_D_com_pontuacao_maxima()
    {
        var pontos = DiscCalculadora.Calcular(Questoes, Responder(_ => "D", _ => "S"));

        Assert.Equal(24, pontos["D"]);
        Assert.Equal(-24, pontos["S"]);
        Assert.Equal(0, pontos["I"]);
        Assert.Equal("D", DiscCalculadora.DefinirPerfil(pontos));
        Assert.Equal(100, DiscCalculadora.Percentual(pontos["D"], 24));
        Assert.Equal(0, DiscCalculadora.Percentual(pontos["S"], 24));
        Assert.Equal(50, DiscCalculadora.Percentual(pontos["I"], 24));
    }

    [Fact]
    public void Dois_fatores_proximos_e_positivos_geram_perfil_combinado()
    {
        // 12 grupos com I e 12 com S como "mais"; C sempre "menos"
        var pontos = DiscCalculadora.Calcular(Questoes, Responder(q => q % 2 == 0 ? "I" : "S", _ => "C"));
        Assert.Equal("IS", DiscCalculadora.DefinirPerfil(pontos));
    }

    [Fact]
    public void Segundo_fator_distante_nao_entra_no_perfil()
    {
        var pontos = new Dictionary<string, int> { ["D"] = 2, ["I"] = 12, ["S"] = -10, ["C"] = -4 };
        Assert.Equal("I", DiscCalculadora.DefinirPerfil(pontos));
    }

    [Fact]
    public void Quatro_fatores_empatados_geram_perfil_equilibrado()
    {
        // Cada fator é "mais" em 6 grupos e "menos" em outros 6: tudo se anula
        string[] f = ["D", "I", "S", "C"];
        var pontos = DiscCalculadora.Calcular(Questoes, Responder(q => f[q % 4], q => f[(q + 1) % 4]));
        Assert.All(pontos.Values, p => Assert.Equal(0, p));
        Assert.Equal("EQ", DiscCalculadora.DefinirPerfil(pontos));

        var resultado = DiscCalculadora.Interpretar(new Avaliacao { PontosD = 0, PontosI = 0, PontosS = 0, PontosC = 0, Perfil = "EQ" }, 24);
        Assert.Equal("EQ", resultado.Perfil);
        Assert.StartsWith("Equilibrado", resultado.Titulo);
        Assert.DoesNotContain("Dominância", resultado.Titulo);
        Assert.All(resultado.Fatores, x => Assert.Equal(50, x.Percentual));
    }

    [Fact]
    public void Respostas_incompletas_sao_rejeitadas()
    {
        var respostas = Responder(_ => "D", _ => "S").Take(10).ToList();
        Assert.Throws<RegraNegocioException>(() => DiscCalculadora.Calcular(Questoes, respostas));
    }

    [Fact]
    public void Mesma_palavra_em_mais_e_menos_e_rejeitada()
    {
        var respostas = Responder(_ => "D", _ => "S");
        respostas[0].MenosAlternativaId = respostas[0].MaisAlternativaId;
        Assert.Throws<RegraNegocioException>(() => DiscCalculadora.Calcular(Questoes, respostas));
    }

    [Fact]
    public void Alternativa_de_outro_grupo_e_rejeitada()
    {
        var respostas = Responder(_ => "D", _ => "S");
        respostas[0].MaisAlternativaId = respostas[1].MaisAlternativaId;
        Assert.Throws<RegraNegocioException>(() => DiscCalculadora.Calcular(Questoes, respostas));
    }

    [Fact]
    public void Interpretacao_de_perfil_combinado_usa_os_dois_fatores()
    {
        var avaliacao = new Avaliacao { PontosD = 10, PontosI = 8, PontosS = -10, PontosC = -8, Perfil = "DI" };
        var resultado = DiscCalculadora.Interpretar(avaliacao, 24);

        Assert.Contains("Dominância", resultado.Titulo);
        Assert.Contains("Influência", resultado.Titulo);
        Assert.Equal(4, resultado.Fatores.Count);
        Assert.Equal(5, resultado.PontosFortes.Count);
    }
}
