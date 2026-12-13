using Disc.Api.Context;
using Disc.Api.Entities;
using Disc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Disc.Api.Repositories;

public class AvaliacaoRepository(AppDbContext db)
{
    private IQueryable<Avaliacao> Completo() => db.Avaliacoes
        .Include(a => a.Colaborador).ThenInclude(c => c.Empresa)
        .Include(a => a.Colaborador).ThenInclude(c => c.Departamento);

    public async Task<(List<Avaliacao> Itens, int Total)> ListarAsync(AvaliacaoFiltro filtro, DateTime agora)
    {
        var query = Completo().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var busca = filtro.Busca.Trim().ToLower();
            query = query.Where(a => a.Colaborador.Nome.ToLower().Contains(busca) || a.Colaborador.Email.ToLower().Contains(busca));
        }
        // "Expirada" não é gravada: é uma pendente cujo prazo venceu.
        query = filtro.Status switch
        {
            StatusAvaliacao.Pendente => query.Where(a => a.Status == StatusAvaliacao.Pendente && a.ExpiraEm >= agora),
            StatusAvaliacao.Expirada => query.Where(a => a.Status == StatusAvaliacao.Pendente && a.ExpiraEm < agora),
            { Length: > 0 } status => query.Where(a => a.Status == status),
            _ => query,
        };
        if (filtro.EmpresaId.HasValue) query = query.Where(a => a.Colaborador.EmpresaId == filtro.EmpresaId);
        if (filtro.DepartamentoId.HasValue) query = query.Where(a => a.Colaborador.DepartamentoId == filtro.DepartamentoId);
        if (filtro.ColaboradorId.HasValue) query = query.Where(a => a.ColaboradorId == filtro.ColaboradorId);
        if (!string.IsNullOrWhiteSpace(filtro.Perfil)) query = query.Where(a => a.Perfil != null && a.Perfil.StartsWith(filtro.Perfil));

        var total = await query.CountAsync();
        var itens = await query.OrderByDescending(a => a.CriadoEm).Skip((filtro.Page - 1) * filtro.PageSize).Take(filtro.PageSize).ToListAsync();
        return (itens, total);
    }

    public Task<Avaliacao?> ObterPorIdAsync(Guid id) => Completo().FirstOrDefaultAsync(a => a.Id == id);

    public Task<Avaliacao?> ObterPorTokenAsync(string token) =>
        Completo().Include(a => a.Respostas).FirstOrDefaultAsync(a => a.Token == token);

    public Task<bool> ExistePendenteAsync(Guid colaboradorId, DateTime agora) =>
        db.Avaliacoes.AnyAsync(a => a.ColaboradorId == colaboradorId && a.Status == StatusAvaliacao.Pendente && a.ExpiraEm >= agora);

    /// <summary>Pendentes convidadas por e-mail antes de <paramref name="convidadasAte"/>, vencendo até <paramref name="vencendoAte"/> e ainda sem lembrete.</summary>
    public Task<List<Avaliacao>> ListarParaLembreteAsync(DateTime agora, DateTime vencendoAte, DateTime convidadasAte) => Completo()
        .Where(a => a.Status == StatusAvaliacao.Pendente && a.ExpiraEm > agora && a.ExpiraEm <= vencendoAte
                    && a.ConviteEnviadoEm != null && a.ConviteEnviadoEm <= convidadasAte && a.LembreteEnviadoEm == null && a.Colaborador.Ativo)
        .OrderBy(a => a.ExpiraEm)
        .ToListAsync();

    public Task<int> ContarPendentesAsync(DateTime agora) =>
        db.Avaliacoes.CountAsync(a => a.Status == StatusAvaliacao.Pendente && a.ExpiraEm >= agora);

    public Task<int> ContarConcluidasAsync(DateTime? desde = null) =>
        db.Avaliacoes.CountAsync(a => a.Status == StatusAvaliacao.Concluida && (desde == null || a.ConcluidaEm >= desde));

    /// <summary>Avaliações concluídas de colaboradores ativos (com colaborador, empresa e departamento).</summary>
    public Task<List<Avaliacao>> ListarConcluidasAsync() => Completo().AsNoTracking()
        .Where(a => a.Status == StatusAvaliacao.Concluida && a.Colaborador.Ativo)
        .OrderByDescending(a => a.ConcluidaEm)
        .ToListAsync();

    public void Adicionar(Avaliacao avaliacao) => db.Avaliacoes.Add(avaliacao);

    public Task SalvarAsync() => db.SaveChangesAsync();
}

public class DiscRepository(AppDbContext db)
{
    public Task<List<DiscQuestao>> ListarQuestoesAsync() => db.DiscQuestoes.AsNoTracking()
        .Include(q => q.Alternativas)
        .OrderBy(q => q.Ordem)
        .ToListAsync();

    public Task<int> ContarQuestoesAsync() => db.DiscQuestoes.CountAsync();
}
