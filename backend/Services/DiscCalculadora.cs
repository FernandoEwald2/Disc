using Disc.Api.Entities;
using Disc.Api.Models;

namespace Disc.Api.Services;

/// <summary>
/// Regras do teste DISC: validação das respostas, pontuação, perfil predominante e interpretação.
/// Em cada grupo o avaliado escolhe a palavra que MAIS (+1) e a que MENOS (-1) o descreve.
/// </summary>
public static class DiscCalculadora
{
    public static readonly string[] Fatores = ["D", "I", "S", "C"];

    /// <summary>Perfil de quem empatou nos quatro fatores: nenhum predomina.</summary>
    public const string Equilibrado = "EQ";

    private record Descricao(string Nome, string Titulo, string Resumo, string[] Fortes, string[] Atencao,
        string[] Comunicar, string[] Motivadores, string Ambiente);

    private static readonly Dictionary<string, Descricao> Descricoes = new()
    {
        ["D"] = new("Dominância", "Executor",
            "Orientado a resultados, direto e competitivo. Decide rápido, gosta de desafios e de ter o controle da situação.",
            ["Toma decisões com rapidez", "Assume a liderança em momentos de crise", "Mantém o foco em metas e resultados", "Enfrenta problemas de frente"],
            ["Pode ser impaciente e pouco ouvinte", "Tende a atropelar processos e pessoas", "Pode soar autoritário", "Tem pouca tolerância a rotina e detalhes"],
            ["Seja direto e objetivo", "Fale de resultados, não de processos", "Apresente opções e deixe-o decidir", "Evite rodeios e excesso de detalhes"],
            ["Desafios e metas ousadas", "Autonomia e poder de decisão", "Reconhecimento por resultados", "Oportunidades de crescimento rápido"],
            "Dinâmico e competitivo, com autonomia, metas claras e espaço para decidir."),
        ["I"] = new("Influência", "Comunicador",
            "Sociável, otimista e persuasivo. Motiva pessoas, cria conexões com facilidade e traz energia para o grupo.",
            ["Comunica-se com facilidade e entusiasmo", "Motiva e engaja equipes", "Constrói redes de relacionamento", "É criativo e aberto a novidades"],
            ["Pode se dispersar e perder prazos", "Tende a evitar detalhes e conflitos", "Pode prometer além do que consegue entregar", "Organização pode ser um desafio"],
            ["Seja amigável e informal", "Dê espaço para ele expor ideias", "Reconheça as conquistas publicamente", "Registre os combinados por escrito"],
            ["Reconhecimento social", "Ambiente descontraído", "Trabalho em equipe", "Variedade e novidade"],
            "Colaborativo e com bastante interação, liberdade de expressão e reconhecimento."),
        ["S"] = new("Estabilidade", "Apoiador",
            "Calmo, leal e paciente. Valoriza harmonia, segurança e cooperação, e entrega com constância.",
            ["Excelente ouvinte e colega de equipe", "Constante e confiável nas entregas", "Mantém a calma sob pressão", "Leal à equipe e à empresa"],
            ["Resiste a mudanças bruscas", "Tem dificuldade em dizer não", "Pode evitar conflitos necessários", "Leva mais tempo para decidir"],
            ["Seja cordial e paciente", "Explique as mudanças com antecedência", "Mostre como as ações afetam as pessoas", "Ofereça segurança e apoio"],
            ["Estabilidade e segurança", "Ambiente harmonioso", "Reconhecimento sincero e individual", "Clareza de papéis"],
            "Estável e previsível, cooperativo e com relações de confiança."),
        ["C"] = new("Conformidade", "Analista",
            "Analítico, preciso e organizado. Valoriza qualidade, regras claras e decisões baseadas em dados.",
            ["Atenção aos detalhes e à qualidade", "Pensamento analítico e lógico", "Organizado e disciplinado", "Segue normas e procedimentos"],
            ["Pode ser crítico ou perfeccionista em excesso", "Demora para decidir sem dados", "Pode parecer distante ou frio", "Resiste a improvisos"],
            ["Traga dados, fatos e evidências", "Seja preciso e organizado", "Dê tempo para análise", "Evite pressão e exageros emocionais"],
            ["Padrões de qualidade claros", "Tempo para fazer bem feito", "Reconhecimento pela competência técnica", "Regras e expectativas definidas"],
            "Organizado, com processos claros, foco em qualidade e pouca improvisação."),
        [Equilibrado] = new("Equilibrado", "Sem fator predominante",
            "Os quatro fatores ficaram com a mesma intensidade, então nenhum estilo se destaca. Pode indicar uma pessoa versátil, que se adapta à situação, ou respostas dadas sem um padrão claro. Converse com a pessoa antes de tirar conclusões.",
            ["Tende a se adaptar a diferentes situações", "Pode transitar entre estilos de trabalho distintos", "Pode ajudar a aproximar perfis diferentes na equipe"],
            ["O resultado não aponta um estilo preferido", "As preferências precisam ser confirmadas em conversa", "Se o resultado não fizer sentido, vale aplicar a avaliação de novo"],
            ["Pergunte como a pessoa prefere receber orientações", "Combine objetividade com abertura para o diálogo", "Ajuste a abordagem conforme a reação dela"],
            ["Pergunte o que mais a motiva no trabalho", "Observe em quais atividades ela se envolve mais"],
            "Não há um ambiente claramente indicado pelo resultado. Investigue as preferências em entrevista ou conversa individual."),
    };

    public static string NomeFator(string fator) => Descricoes[fator].Nome;

    /// <summary>Valida as respostas e devolve a pontuação líquida de cada fator.</summary>
    public static Dictionary<string, int> Calcular(IReadOnlyCollection<DiscQuestao> questoes, IReadOnlyCollection<RespostaItem> respostas)
    {
        if (respostas.Count != questoes.Count || respostas.Select(r => r.QuestaoId).Distinct().Count() != questoes.Count)
            throw new RegraNegocioException("Responda todos os grupos do questionário.");

        var pontos = Fatores.ToDictionary(f => f, _ => 0);
        foreach (var resposta in respostas)
        {
            var questao = questoes.FirstOrDefault(q => q.Id == resposta.QuestaoId)
                          ?? throw new RegraNegocioException("Resposta para um grupo inexistente.");
            if (resposta.MaisAlternativaId == resposta.MenosAlternativaId)
                throw new RegraNegocioException("Escolha palavras diferentes para MAIS e MENOS em cada grupo.");

            var mais = questao.Alternativas.FirstOrDefault(a => a.Id == resposta.MaisAlternativaId);
            var menos = questao.Alternativas.FirstOrDefault(a => a.Id == resposta.MenosAlternativaId);
            if (mais is null || menos is null) throw new RegraNegocioException("Alternativa inválida.");

            pontos[mais.Fator]++;
            pontos[menos.Fator]--;
        }
        return pontos;
    }

    /// <summary>
    /// Fator com maior pontuação; inclui o segundo quando ele também é positivo e está próximo (até 4 pontos).
    /// Com os quatro empatados, o perfil é equilibrado.
    /// </summary>
    public static string DefinirPerfil(IReadOnlyDictionary<string, int> pontos)
    {
        if (Empatados(pontos)) return Equilibrado;
        var ordem = Fatores.OrderByDescending(f => pontos[f]).ThenBy(f => Array.IndexOf(Fatores, f)).ToList();
        var (primeiro, segundo) = (ordem[0], ordem[1]);
        return pontos[segundo] > 0 && pontos[primeiro] - pontos[segundo] <= 4 ? primeiro + segundo : primeiro;
    }

    private static bool Empatados(IReadOnlyDictionary<string, int> valores) => Fatores.All(f => valores[f] == valores[Fatores[0]]);

    /// <summary>Converte a pontuação (-n a +n) em percentual de 0 a 100.</summary>
    public static int Percentual(int pontos, int totalQuestoes) =>
        totalQuestoes == 0 ? 0 : (int)Math.Round((pontos + totalQuestoes) * 100.0 / (2 * totalQuestoes));

    public static PercentuaisDisc Percentuais(Avaliacao a, int totalQuestoes) => new(
        Percentual(a.PontosD ?? 0, totalQuestoes), Percentual(a.PontosI ?? 0, totalQuestoes),
        Percentual(a.PontosS ?? 0, totalQuestoes), Percentual(a.PontosC ?? 0, totalQuestoes));

    /// <summary>
    /// Aderência (0 a 100) entre o resultado da pessoa e o perfil ideal do cargo: 100 = igual ao ideal,
    /// 50 = sem traço marcante (tudo em 50%), 0 = oposto ao ideal.
    /// Cada fator pesa mais quanto mais o ideal se afasta de 50, ou seja, quanto mais o cargo o exige (alto ou baixo).
    /// </summary>
    /// <remarks>
    /// Em cargos com ideal quase neutro, a distância de referência tem um mínimo: ali o perfil equilibrado
    /// combina de verdade (nota acima de 50) e pequenas diferenças não derrubam a nota.
    /// </remarks>
    public static int Aderencia(PercentuaisDisc real, PercentuaisDisc ideal)
    {
        const int neutro = 50, pesoMinimo = 10;
        const double referenciaMinima = 20;
        (int Real, int Ideal)[] fatores = [(real.D, ideal.D), (real.I, ideal.I), (real.S, ideal.S), (real.C, ideal.C)];

        int Peso(int valorIdeal) => pesoMinimo + Math.Abs(valorIdeal - neutro);
        double pesoTotal = fatores.Sum(f => Peso(f.Ideal));
        var distancia = fatores.Sum(f => Peso(f.Ideal) * Math.Abs(f.Real - f.Ideal)) / pesoTotal;
        var distanciaNeutro = fatores.Sum(f => Peso(f.Ideal) * Math.Abs(neutro - f.Ideal)) / pesoTotal;

        return Math.Clamp((int)Math.Round(100 - 50 * distancia / Math.Max(referenciaMinima, distanciaNeutro)), 0, 100);
    }

    /// <summary>Perfil predominante de um cargo: o maior fator, mais o segundo se for alto (50+) e próximo (até 15). Quatro iguais: equilibrado.</summary>
    public static string PerfilIdeal(PercentuaisDisc ideal)
    {
        var valores = new Dictionary<string, int> { ["D"] = ideal.D, ["I"] = ideal.I, ["S"] = ideal.S, ["C"] = ideal.C };
        if (Empatados(valores)) return Equilibrado;
        var ordem = Fatores.OrderByDescending(f => valores[f]).ThenBy(f => Array.IndexOf(Fatores, f)).ToList();
        var (primeiro, segundo) = (ordem[0], ordem[1]);
        return valores[segundo] >= 50 && valores[primeiro] - valores[segundo] <= 15 ? primeiro + segundo : primeiro;
    }

    public static ResultadoDisc Interpretar(Avaliacao a, int totalQuestoes)
    {
        var pontos = new Dictionary<string, int>
        {
            ["D"] = a.PontosD ?? 0, ["I"] = a.PontosI ?? 0, ["S"] = a.PontosS ?? 0, ["C"] = a.PontosC ?? 0,
        };
        var perfil = a.Perfil ?? DefinirPerfil(pontos);
        var principal = Descricoes[perfil == Equilibrado ? perfil : perfil[..1]];
        var secundario = perfil != Equilibrado && perfil.Length > 1 ? Descricoes[perfil[1..2]] : null;

        var fatores = Fatores.Select(f => new FatorResultado(f, Descricoes[f].Nome, pontos[f], Percentual(pontos[f], totalQuestoes))).ToList();

        if (secundario is null)
            return new ResultadoDisc(perfil, $"{principal.Nome} — {principal.Titulo}", principal.Resumo, fatores,
                principal.Fortes, principal.Atencao, principal.Comunicar, principal.Motivadores, principal.Ambiente);

        return new ResultadoDisc(perfil,
            $"{principal.Nome} + {secundario.Nome} — {principal.Titulo} / {secundario.Titulo}",
            $"{principal.Resumo} Também apresenta traços fortes de {secundario.Nome.ToLowerInvariant()}: {char.ToLowerInvariant(secundario.Resumo[0])}{secundario.Resumo[1..]}",
            fatores,
            [.. principal.Fortes.Take(3), .. secundario.Fortes.Take(2)],
            [.. principal.Atencao.Take(3), .. secundario.Atencao.Take(2)],
            [.. principal.Comunicar.Take(3), .. secundario.Comunicar.Take(1)],
            [.. principal.Motivadores.Take(3), .. secundario.Motivadores.Take(1)],
            principal.Ambiente);
    }
}
