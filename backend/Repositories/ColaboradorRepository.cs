using Disc.Api.Context;
using Disc.Api.Entities;
using Disc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Repositories;

public class ColaboradorRepository(AppDbContext db)
{
    private IQueryable<Colaborador> Completo() => db.Colaboradores
        .Include(c => c.Empresa)
        .Include(c => c.Departamento)
        .Include(c => c.Avaliacoes.Where(a => a.Status == StatusAvaliacao.Concluida).OrderByDescending(a => a.ConcluidaEm).Take(1));

    public async Task<(List<Colaborador> Itens, int Total)> ListarAsync(ColaboradorFiltro filtro)
    {
        var query = Completo().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var busca = filtro.Busca.Trim().ToLower();
            query = query.Where(c => c.Nome.ToLower().Contains(busca) || c.Email.ToLower().Contains(busca)
                                     || (c.Cargo != null && c.Cargo.ToLower().Contains(busca)));
        }
        if (filtro.EmpresaId.HasValue) query = query.Where(c => c.EmpresaId == filtro.EmpresaId);
        if (filtro.DepartamentoId.HasValue) query = query.Where(c => c.DepartamentoId == filtro.DepartamentoId);
        if (!string.IsNullOrWhiteSpace(filtro.Tipo)) query = query.Where(c => c.Tipo == filtro.Tipo);
        if (filtro.Ativo.HasValue) query = query.Where(c => c.Ativo == filtro.Ativo);

        var total = await query.CountAsync();
        var itens = await query.OrderBy(c => c.Nome).Skip((filtro.Page - 1) * filtro.PageSize).Take(filtro.PageSize).ToListAsync();
        return (itens, total);
    }

    public Task<Colaborador?> ObterPorIdAsync(Guid id) => Completo().FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> ExisteCpfAsync(string cpf, Guid? ignorarId = null) =>
        db.Colaboradores.AnyAsync(c => c.Cpf == cpf && c.Id != ignorarId);

    public Task<Colaborador?> ObterParaAnonimizarAsync(Guid id) =>
        db.Colaboradores.Include(c => c.Avaliacoes).ThenInclude(a => a.Respostas).FirstOrDefaultAsync(c => c.Id == id);

    /// <summary>Inativos, ainda não anonimizados, que foram inativados antes da data limite.</summary>
    public Task<List<Colaborador>> ListarParaRetencaoAsync(DateTime inativadosAntesDe) => db.Colaboradores
        .Include(c => c.Avaliacoes).ThenInclude(a => a.Respostas)
        .Where(c => !c.Ativo && c.AnonimizadoEm == null && c.InativadoEm != null && c.InativadoEm < inativadosAntesDe)
        .ToListAsync();

    public Task<int> ContarAtivosAsync() => db.Colaboradores.CountAsync(c => c.Ativo);

    public void Adicionar(Colaborador colaborador) => db.Colaboradores.Add(colaborador);

    public Task SalvarAsync() => db.SaveChangesAsync();
}
