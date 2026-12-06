namespace Disc.Api.Entities;

public class Empresa : EntityBase
{
    public string Nome { get; set; } = null!;
    public string? Cnpj { get; set; }
    public ICollection<Departamento> Departamentos { get; set; } = new List<Departamento>();
}

public class Departamento : EntityBase
{
    public Guid EmpresaId { get; set; }
    public string Nome { get; set; } = null!;
    public Empresa Empresa { get; set; } = null!;
}
