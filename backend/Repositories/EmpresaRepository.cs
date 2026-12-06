using Disc.Api.Context;
using Disc.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Repositories;

public class EmpresaRepository(AppDbContext db)
{
    public async Task<List<(Empresa Empresa, int Departamentos, int Colaboradores)>> ListarAsync(string? busca, bool? ativo)
    {
        var query = db.Empresas.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(busca))
        {
            var termo = busca.Trim().ToLower();
            query = query.Where(e => e.Nome.ToLower().Contains(termo) || (e.Cnpj != null && e.Cnpj.ToLower().Contains(termo)));
        }
        if (ativo.HasValue) query = query.Where(e => e.Ativo == ativo);

        var itens = await query.OrderBy(e => e.Nome)
            .Select(e => new
            {
                Empresa = e,
                Departamentos = e.Departamentos.Count(d => d.Ativo),
                Colaboradores = db.Colaboradores.Count(c => c.EmpresaId == e.Id && c.Ativo),
            })
            .ToListAsync();
        return itens.Select(x => (x.Empresa, x.Departamentos, x.Colaboradores)).ToList();
    }

    public Task<Empresa?> ObterPorIdAsync(Guid id) => db.Empresas.FirstOrDefaultAsync(e => e.Id == id);

    public Task<bool> ExisteCnpjAsync(string cnpj, Guid? ignorarId = null) =>
        db.Empresas.AnyAsync(e => e.Cnpj == cnpj && e.Id != ignorarId);

    public Task<int> ContarAtivasAsync() => db.Empresas.CountAsync(e => e.Ativo);

    public void Adicionar(Empresa empresa) => db.Empresas.Add(empresa);

    public Task SalvarAsync() => db.SaveChangesAsync();
}

public class DepartamentoRepository(AppDbContext db)
{
    public Task<List<Departamento>> ListarAsync(Guid? empresaId, string? busca, bool? ativo)
    {
        var query = db.Departamentos.AsNoTracking().Include(d => d.Empresa).AsQueryable();
        if (empresaId.HasValue) query = query.Where(d => d.EmpresaId == empresaId);
        if (!string.IsNullOrWhiteSpace(busca)) query = query.Where(d => d.Nome.ToLower().Contains(busca.Trim().ToLower()));
        if (ativo.HasValue) query = query.Where(d => d.Ativo == ativo);
        return query.OrderBy(d => d.Empresa.Nome).ThenBy(d => d.Nome).ToListAsync();
    }

    public Task<Departamento?> ObterPorIdAsync(Guid id) =>
        db.Departamentos.Include(d => d.Empresa).FirstOrDefaultAsync(d => d.Id == id);

    public Task<bool> ExisteNomeAsync(Guid empresaId, string nome, Guid? ignorarId = null) =>
        db.Departamentos.AnyAsync(d => d.EmpresaId == empresaId && d.Nome.ToLower() == nome.ToLower() && d.Id != ignorarId);

    public void Adicionar(Departamento departamento) => db.Departamentos.Add(departamento);

    public Task SalvarAsync() => db.SaveChangesAsync();
}
