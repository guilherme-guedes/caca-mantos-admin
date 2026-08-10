using CacaMantos.Admin.Outbox.Produtor.Aplicacao;
using CacaMantos.Admin.Outbox.Produtor.Config;
using Microsoft.Extensions.Options;

namespace CacaMantos.Admin.Outbox.Produtor.Workers
{
    internal sealed class PublicadorOutboxWorker(IServiceScopeFactory scopeFactory, IOptions<OutboxOptions> options, ILogger<PublicadorOutboxWorker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            TimeSpan intervalo = TimeSpan.FromSeconds(options.Value.IntervaloSegundos);
            logger.LogInformation("Publicador outbox iniciado. Intervalo {IntervaloSegundos}s, lote {TamanhoLote}.", options.Value.IntervaloSegundos, options.Value.TamanhoLote);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
                    PublicarAlteracoesOutboxHandler handler = scope.ServiceProvider.GetRequiredService<PublicarAlteracoesOutboxHandler>();
                    await handler.ExecutarAsync(stoppingToken).ConfigureAwait(false);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Erro no ciclo de publicação do outbox.");
                }

                await Task.Delay(intervalo, stoppingToken).ConfigureAwait(false);
            }
        }
    }
}
