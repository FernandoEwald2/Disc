using Disc.Api.Repositories;

namespace Disc.Api.Services;

/// <summary>
/// Lembra uma única vez quem recebeu o convite por e-mail e ainda não respondeu, perto do vencimento do link.
/// </summary>
public class LembreteService(AvaliacaoRepository avaliacoes, IEnvioEmail envio, ModelosEmail modelos, IConfiguration configuration,
    TimeProvider relogio, ILogger<LembreteService> logger)
{
    /// <summary>Dias antes do vencimento para lembrar. 0 desliga.</summary>
    public int DiasAntes => Math.Max(0, configuration.GetValue("Email:LembreteDias", 2));

    public async Task<int> EnviarPendentesAsync(CancellationToken cancellationToken = default)
    {
        if (!envio.Ativo || DiasAntes == 0) return 0;
        if (relogio.GetLocalNow().Hour is < 8 or >= 20) return 0; // só em horário comercial estendido

        var agora = relogio.GetUtcNow().UtcDateTime;
        var enviados = 0;
        // Convite com menos de 24 h não recebe lembrete (links de validade curta)
        foreach (var avaliacao in await avaliacoes.ListarParaLembreteAsync(agora, agora.AddDays(DiasAntes), agora.AddHours(-24)))
        {
            try
            {
                await envio.EnviarAsync(modelos.Lembrete(avaliacao), cancellationToken);
                avaliacao.LembreteEnviadoEm = agora;
                await avaliacoes.SalvarAsync(); // um a um: uma falha adiante não repete os já enviados
                enviados++;
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Falha ao enviar o lembrete da avaliação {Id}.", avaliacao.Id);
            }
        }
        return enviados;
    }
}

/// <summary>Verifica os lembretes de hora em hora.</summary>
public class LembreteWorker(IServiceScopeFactory scopes, ILogger<LembreteWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
            using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
            do
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    var total = await scope.ServiceProvider.GetRequiredService<LembreteService>().EnviarPendentesAsync(stoppingToken);
                    if (total > 0) logger.LogInformation("{Total} lembrete(s) de avaliação enviado(s).", total);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Falha na rotina de lembretes.");
                }
            } while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // API encerrando
        }
    }
}
