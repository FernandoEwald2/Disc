namespace Disc.Api.Entities;

/// <summary>
/// Base de todas as entidades: chave, status lógico (delete lógico) e data de criação.
/// </summary>
public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
