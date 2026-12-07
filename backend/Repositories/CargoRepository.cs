using Disc.Api.Context;
using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Repositories;

public class CargoRepository(AppDbContext db)
{
    public Task<List<Cargo>> ListarAsync(Guid? empresaId, string? busca, bool? ativo)
    {
        var query = db.Cargos.Include(c => c.Empresa).AsNoTracking();
        // Filtrar por empresa traz também os cargos que valem para todas.
        if (empresaId.HasValue) query = query.Where(c => c.EmpresaId == null || c.EmpresaId == empresaId);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(c => c.Nome.ToLower().Contains(termo));
        }
        if (ativo.HasValue) query = query.Where(c => c.Ativo == ativo);
        return query.OrderBy(c => c.Nome).ToListAsync();
    }

    public Task<Cargo?> ObterPorIdAsync(Guid id) => db.Cargos.Include(c => c.Empresa).FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteNomeAsync(Guid? empresaId, string nome, Guid ignorarId) =>
        db.Cargos.AnyAsync(c => c.EmpresaId == empresaId && c.Nome.ToLower() == nome.ToLower() && c.Id != ignorarId);

    public void Adicionar(Cargo cargo) => db.Cargos.Add(cargo);

    public Task SalvarAsync() => db.SaveChangesAsync();
}
