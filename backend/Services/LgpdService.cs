using Disc.Api.Entities;
using Disc.Api.Repositories;

namespace Disc.Api.Services;

/// <summary>
/// Regras de proteção de dados (LGPD): anonimização de quem sai da base e prazo de retenção.
/// Anonimizar apaga os dados pessoais e as respostas detalhadas; o perfil DISC fica só nas estatísticas.
/// </summary>
public class LgpdService(ColaboradorRepository colaboradores, IConfiguration configuration, TimeProvider relogio)
{
    public const string NomeAnonimizado = "Pessoa anonimizada";
    public const string EmailAnonimizado = "anonimizado@anonimizado.invalid";

    private DateTime Agora => relogio.GetUtcNow().UtcDateTime;

    /// <summary>Meses que um colaborador inativo fica na base antes de ser anonimizado. 0 desliga a rotina.</summary>
    public int MesesRetencao => Math.Max(0, configuration.GetValue("Lgpd:MesesRetencao", 24));

    public async Task AnonimizarAsync(Guid colaboradorId)
    {
        var colaborador = await colaboradores.ObterParaAnonimizarAsync(colaboradorId)
                          ?? throw new NaoEncontradoException("Colaborador não encontrado.");
        if (colaborador.AnonimizadoEm is not null) throw new RegraNegocioException("Este colaborador já foi anonimizado.");
        if (colaborador.Ativo) throw new RegraNegocioException("Inative o colaborador antes de anonimizar: a anonimização não pode ser desfeita.");
        Anonimizar(colaborador);
        await colaboradores.SalvarAsync();
    }

    /// <summary>Anonimiza os colaboradores inativos há mais tempo que o prazo de retenção. Devolve quantos foram anonimizados.</summary>
    public async Task<int> AplicarRetencaoAsync()
    {
        if (MesesRetencao == 0) return 0;
        var vencidos = await colaboradores.ListarParaRetencaoAsync(Agora.AddMonths(-MesesRetencao));
        foreach (var colaborador in vencidos) Anonimizar(colaborador);
        await colaboradores.SalvarAsync();
        return vencidos.Count;
    }

    private void Anonimizar(Colaborador c)
    {
        foreach (var avaliacao in c.Avaliacoes)
        {
            if (avaliacao.Status == StatusAvaliacao.Pendente)
            {
                avaliacao.Status = StatusAvaliacao.Cancelada;
                avaliacao.Ativo = false;
            }
            avaliacao.Respostas.Clear(); // as respostas palavra a palavra saem; a pontuação fica
        }

        c.Nome = NomeAnonimizado;
        c.Email = EmailAnonimizado;
        c.Cpf = null;
        c.Telefone = null;
        c.Ativo = false;
        c.InativadoEm ??= Agora;
        c.AnonimizadoEm = Agora;
    }
}

/// <summary>Executa a rotina de retenção da LGPD uma vez por dia.</summary>
public class RetencaoLgpdWorker(IServiceScopeFactory scopes, ILogger<RetencaoLgpdWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // deixa a API subir e aplicar as migrations
            using var timer = new PeriodicTimer(TimeSpan.FromHours(24));
            do
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    var total = await scope.ServiceProvider.GetRequiredService<LgpdService>().AplicarRetencaoAsync();
                    if (total > 0) logger.LogInformation("LGPD: {Total} colaborador(es) anonimizado(s) por prazo de retenção.", total);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Falha na rotina de retenção da LGPD.");
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // API encerrando
        }
    }
}
