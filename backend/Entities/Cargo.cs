namespace Disc.Api.Entities;

/// <summary>
/// Cargo ou vaga com o perfil DISC desejado pelo RH. Serve para medir a aderência de candidatos e colaboradores.
/// </summary>
public class Cargo : EntityBase
{
    /// <summary>Empresa do cargo. Nulo vale para todas as empresas.</summary>
    public Guid? EmpresaId { get; set; }
    public string Nome { get; set; } = null!;
    public string? Descricao { get; set; }

    /// <summary>Intensidade ideal de cada fator, de 0 a 100 (mesma escala do relatório).</summary>
    public int IdealD { get; set; }
    public int IdealI { get; set; }
    public int IdealS { get; set; }
    public int IdealC { get; set; }

    public Empresa? Empresa { get; set; }
}
