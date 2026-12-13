using Disc.Api.Models;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

public class DashboardService(
    AvaliacaoRepository avaliacoes,
    ColaboradorRepository colaboradores,
    EmpresaRepository empresas,
    TimeProvider relogio)
{
    public async Task<DashboardResponse> ObterAsync()
    {
        var agora = relogio.GetUtcNow().UtcDateTime;
        var concluidas = await avaliacoes.ListarConcluidasAsync();

        // Considera apenas a avaliação mais recente de cada colaborador.
        var atuais = concluidas.GroupBy(a => a.ColaboradorId).Select(g => g.First()).ToList();

        var distribuicao = DiscCalculadora.Fatores
            .Select(f => new ContagemPerfil(f, DiscCalculadora.NomeFator(f), atuais.Count(a => a.Perfil?.StartsWith(f) == true)))
            .ToList();
        var equilibrados = atuais.Count(a => a.Perfil == DiscCalculadora.Equilibrado);
        if (equilibrados > 0)
            distribuicao.Add(new ContagemPerfil(DiscCalculadora.Equilibrado, DiscCalculadora.NomeFator(DiscCalculadora.Equilibrado), equilibrados));

        var porDepartamento = atuais
            .GroupBy(a => new { a.Colaborador.DepartamentoId, Departamento = a.Colaborador.Departamento?.Nome ?? "Sem departamento", Empresa = a.Colaborador.Empresa.Nome })
            .Select(g => new ResumoDepartamento(g.Key.DepartamentoId, g.Key.Departamento, g.Key.Empresa, g.Count(),
                g.Count(a => a.Perfil!.StartsWith('D')), g.Count(a => a.Perfil!.StartsWith('I')),
                g.Count(a => a.Perfil!.StartsWith('S')), g.Count(a => a.Perfil!.StartsWith('C')),
                g.Count(a => a.Perfil == DiscCalculadora.Equilibrado)))
            .OrderByDescending(r => r.Avaliados)
            .ToList();

        var ultimas = concluidas.Take(5).Select(a => new AvaliacaoResponse(a.Id, a.ColaboradorId, a.Colaborador.Nome, a.Colaborador.Email,
            a.Colaborador.Empresa.Nome, a.Colaborador.Departamento?.Nome, a.Colaborador.Cargo, a.Status, a.Token,
            a.CriadoEm, a.ExpiraEm, a.ConcluidaEm, a.Perfil, a.ConsentimentoEm,
            a.ConviteEnviadoEm, a.LembreteEnviadoEm)).ToList();

        return new DashboardResponse(
            await colaboradores.ContarAtivosAsync(),
            await empresas.ContarAtivasAsync(),
            await avaliacoes.ContarPendentesAsync(agora),
            await avaliacoes.ContarConcluidasAsync(),
            await avaliacoes.ContarConcluidasAsync(agora.AddDays(-30)),
            distribuicao, porDepartamento, ultimas);
    }
}
