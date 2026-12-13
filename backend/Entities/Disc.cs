namespace Disc.Api.Entities;

/// <summary>
/// Grupo de 4 palavras do questionário DISC. O avaliado escolhe a que MAIS e a que MENOS o descreve.
/// </summary>
public class DiscQuestao
{
    public int Id { get; set; }
    public int Ordem { get; set; }
    public ICollection<DiscAlternativa> Alternativas { get; set; } = new List<DiscAlternativa>();
}

public class DiscAlternativa
{
    public int Id { get; set; }
    public int QuestaoId { get; set; }
    public int Ordem { get; set; }
    public string Texto { get; set; } = null!;

    /// <summary>Fator DISC representado: D, I, S ou C.</summary>
    public string Fator { get; set; } = null!;
}

/// <summary>
/// Aplicação do questionário para um colaborador. É respondida por link público (token).
/// </summary>
public class Avaliacao : EntityBase
{
    public Guid ColaboradorId { get; set; }
    public string Token { get; set; } = null!;
    public string Status { get; set; } = StatusAvaliacao.Pendente;
    public DateTime ExpiraEm { get; set; }
    public DateTime? ConcluidaEm { get; set; }
    public string? CriadoPor { get; set; }

    /// <summary>Último envio do convite por e-mail pelo sistema (nulo = link enviado só por fora).</summary>
    public DateTime? ConviteEnviadoEm { get; set; }
    public DateTime? LembreteEnviadoEm { get; set; }

    /// <summary>Quando o avaliado aceitou o termo de consentimento (LGPD) ao responder.</summary>
    public DateTime? ConsentimentoEm { get; set; }

    /// <summary>Pontuação líquida (escolhas "mais" - escolhas "menos") de cada fator.</summary>
    public int? PontosD { get; set; }
    public int? PontosI { get; set; }
    public int? PontosS { get; set; }
    public int? PontosC { get; set; }

    /// <summary>Perfil predominante, ex.: "D" ou "IS"; "EQ" quando os quatro fatores empatam.</summary>
    public string? Perfil { get; set; }

    public Colaborador Colaborador { get; set; } = null!;
    public ICollection<AvaliacaoResposta> Respostas { get; set; } = new List<AvaliacaoResposta>();
}

public class AvaliacaoResposta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AvaliacaoId { get; set; }
    public int QuestaoId { get; set; }
    public int MaisAlternativaId { get; set; }
    public int MenosAlternativaId { get; set; }
}

public static class StatusAvaliacao
{
    public const string Pendente = "Pendente";
    public const string Concluida = "Concluida";
    public const string Cancelada = "Cancelada";
    public const string Expirada = "Expirada";
}
