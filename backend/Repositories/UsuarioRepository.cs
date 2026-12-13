using Disc.Api.Context;
using Disc.Api.Entities;
using Disc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Repositories;

public class UsuarioRepository(AppDbContext db)
{
    private IQueryable<Usuario> ComPerfis() => db.Usuarios.Include(u => u.Perfis).ThenInclude(p => p.Perfil);

    public Task<Usuario?> ObterPorIdAsync(Guid id) => ComPerfis().FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> ObterPorLoginAsync(string login) =>
        ComPerfis().FirstOrDefaultAsync(u => u.Login.ToLower() == login.ToLower());

    public Task<Usuario?> ObterPorLoginOuEmailAsync(string valor) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Login.ToLower() == valor.ToLower() || u.Email.ToLower() == valor.ToLower());

    public Task<Usuario?> ObterPorRecuperacaoAsync(string hash) => db.Usuarios.FirstOrDefaultAsync(u => u.RecuperacaoHash == hash);

    public async Task<(List<Usuario> Itens, int Total)> ListarAsync(FiltroPaginado filtro)
    {
        var query = ComPerfis().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var busca = filtro.Busca.Trim().ToLower();
            query = query.Where(u => u.Nome.ToLower().Contains(busca) || u.Login.ToLower().Contains(busca) || u.Email.ToLower().Contains(busca));
        }
        if (filtro.Ativo.HasValue) query = query.Where(u => u.Ativo == filtro.Ativo);

        var total = await query.CountAsync();
        var itens = await query.OrderBy(u => u.Nome).Skip((filtro.Page - 1) * filtro.PageSize).Take(filtro.PageSize).ToListAsync();
        return (itens, total);
    }

    public Task<bool> ExisteLoginAsync(string login, Guid? ignorarId = null) =>
        db.Usuarios.AnyAsync(u => u.Login.ToLower() == login.ToLower() && u.Id != ignorarId);

    public Task<bool> ExisteEmailAsync(string email, Guid? ignorarId = null) =>
        db.Usuarios.AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.Id != ignorarId);

    public Task<bool> ExisteAlgumAsync() => db.Usuarios.AnyAsync();

    public Task<bool> ExisteAdminAtivoAsync(Guid? ignorarId = null) =>
        db.Usuarios.AnyAsync(u => u.Ativo && u.Id != ignorarId && u.Perfis.Any(p => p.Perfil.Nome == PerfisSistema.Admin && p.Perfil.Ativo));

    public void Adicionar(Usuario usuario) => db.Usuarios.Add(usuario);

    public Task SalvarAsync() => db.SaveChangesAsync();
}

public class PerfilRepository(AppDbContext db)
{
    public Task<List<Perfil>> ListarAsync() => db.Perfis.AsNoTracking().OrderBy(p => p.Nome).ToListAsync();

    public Task<Perfil?> ObterPorIdAsync(Guid id) => db.Perfis.FirstOrDefaultAsync(p => p.Id == id);

    public Task<Perfil?> ObterPorNomeAsync(string nome) => db.Perfis.FirstOrDefaultAsync(p => p.Nome.ToLower() == nome.ToLower());

    public Task<List<Perfil>> ObterPorIdsAsync(IEnumerable<Guid> ids) => db.Perfis.Where(p => ids.Contains(p.Id)).ToListAsync();

    public Task<bool> ExisteNomeAsync(string nome, Guid? ignorarId = null) =>
        db.Perfis.AnyAsync(p => p.Nome.ToLower() == nome.ToLower() && p.Id != ignorarId);

    public void Adicionar(Perfil perfil) => db.Perfis.Add(perfil);

    public Task SalvarAsync() => db.SaveChangesAsync();
}
