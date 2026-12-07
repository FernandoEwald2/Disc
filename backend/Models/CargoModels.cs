using System.ComponentModel.DataAnnotations;

namespace Disc.Api.Models;

public class CargoRequest
{
    /// <summary>Empresa do cargo. Vazio vale para todas.</summary>
    public Guid? EmpresaId { get; set; }

    [Required(ErrorMessage = "Informe o nome do cargo."), StringLength(100)]
    public string Nome { get; set; } = "";

    [StringLength(500)]
    public string? Descricao { get; set; }

    [Range(0, 100, ErrorMessage = "Os valores ideais ficam entre 0 e 100.")] public int IdealD { get; set; }
    [Range(0, 100, ErrorMessage = "Os valores ideais ficam entre 0 e 100.")] public int IdealI { get; set; }
    [Range(0, 100, ErrorMessage = "Os valores ideais ficam entre 0 e 100.")] public int IdealS { get; set; }
    [Range(0, 100, ErrorMessage = "Os valores ideais ficam entre 0 e 100.")] public int IdealC { get; set; }
}

public record CargoResponse(Guid Id, Guid? EmpresaId, string? EmpresaNome, string Nome, string? Descricao,
    int IdealD, int IdealI, int IdealS, int IdealC, string PerfilIdeal, bool Ativo, DateTime CriadoEm);

public class RankingFiltro
{
    public Guid? EmpresaId { get; set; }
    public Guid? DepartamentoId { get; set; }
    public string? Tipo { get; set; }
}

/// <summary>Percentual (0 a 100) de cada fator.</summary>
public record PercentuaisDisc(int D, int I, int S, int C);

/// <summary>Colaborador com a última avaliação concluída e a aderência ao cargo.</summary>
public record RankingItem(Guid ColaboradorId, string Nome, string Tipo, string EmpresaNome, string? DepartamentoNome,
    Guid AvaliacaoId, string Perfil, DateTime ConcluidaEm, int Aderencia, PercentuaisDisc Percentuais);

public record RankingResponse(CargoResponse Cargo, IReadOnlyList<RankingItem> Itens);

/// <summary>Aderência de uma avaliação a um cargo.</summary>
public record AderenciaCargo(Guid CargoId, string Nome, string? EmpresaNome, string PerfilIdeal, int Aderencia, PercentuaisDisc Ideal);
