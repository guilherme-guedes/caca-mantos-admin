using CacaMantos.Admin.Outbox.Consumidor.Aplicacao;
using CacaMantos.Admin.Outbox.Consumidor.Config;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Globalization;

namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache
{
    internal sealed class ConsumidorCacheWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqConsumidorOptions> options,
        ILogger<ConsumidorCacheWorker> logger) : BackgroundService
    {
        private const string HeaderTentativas = "x-tentativas";
        private const string HeaderTipo = "x-tipo";
        private readonly RabbitMqConsumidorOptions consumidorOptions = options.Value;
        private readonly RabbitMqConsumidorDestinoOptions cacheOptions = options.Value.Cache;
        private IConnection? conexao;
        private IChannel? canalConsumo;
        private IChannel? canalPublicacao;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ConnectionFactory factory = new() { Uri = consumidorOptions.MontarUri() };
            conexao = await factory.CreateConnectionAsync(stoppingToken).ConfigureAwait(false);
            canalConsumo = await conexao.CreateChannelAsync(cancellationToken: stoppingToken).ConfigureAwait(false);
            canalPublicacao = await conexao.CreateChannelAsync(cancellationToken: stoppingToken).ConfigureAwait(false);

            await canalConsumo.BasicQosAsync(prefetchSize: 0, prefetchCount: 10, global: false, cancellationToken: stoppingToken).ConfigureAwait(false);

            AsyncEventingBasicConsumer consumer = new(canalConsumo);
            consumer.ReceivedAsync += async (_, evento) => await ProcessarMensagemAsync(evento, stoppingToken).ConfigureAwait(false);

            await canalConsumo.BasicConsumeAsync(cacheOptions.Fila, autoAck: false, consumer, stoppingToken).ConfigureAwait(false);
            logger.LogInformation("Consumidor cache conectado ao RabbitMQ. Fila {Fila}.", cacheOptions.Fila);

            await Task.Delay(Timeout.Infinite, stoppingToken).ConfigureAwait(false);
        }

        private async Task ProcessarMensagemAsync(BasicDeliverEventArgs evento, CancellationToken cancellationToken)
        {
            if (canalConsumo is null)
                return;

            string tipo = ObterTipo(evento);
            int tentativaAtual = ObterTentativas(evento.BasicProperties.Headers);

            try
            {
                await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();

                ProcessarAlteracaoCacheHandler handler = scope.ServiceProvider.GetRequiredService<ProcessarAlteracaoCacheHandler>();
                await handler.ExecutarAsync(tipo, evento.Body, tentativaAtual, cancellationToken).ConfigureAwait(false);
                await canalConsumo.BasicAckAsync(evento.DeliveryTag, multiple: false, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                int proximaTentativa = tentativaAtual + 1;

                if (proximaTentativa <= consumidorOptions.MaxTentativas)
                {
                    int ttlMs = ObterTTLRetry(proximaTentativa);
                    await RepublicarRetryAsync(evento, proximaTentativa, ttlMs, cancellationToken).ConfigureAwait(false);
                    await canalConsumo.BasicAckAsync(evento.DeliveryTag, multiple: false, cancellationToken).ConfigureAwait(false);

                    logger.LogWarning(ex, "Mensagem {DeliveryTag} tipo {Tipo} agendada para retry {Tentativa}/{MaxTentativas} em {TtlMs}ms via {RetryExchange} RK {RoutingKeyRetry}.",
                        evento.DeliveryTag, tipo, proximaTentativa, consumidorOptions.MaxTentativas, ttlMs, consumidorOptions.RetryExchange, cacheOptions.RoutingKeyRetry);

                    return;
                }

                logger.LogError(ex, "Mensagem {DeliveryTag} tipo {Tipo} esgotou {MaxTentativas} tentativas. Enviando para DLQ via Nack na fila {Fila}.",
                    evento.DeliveryTag, tipo, consumidorOptions.MaxTentativas, cacheOptions.Fila);

                await canalConsumo.BasicNackAsync(evento.DeliveryTag, multiple: false, requeue: false, cancellationToken).ConfigureAwait(false);
            }
        }

        private async Task RepublicarRetryAsync(BasicDeliverEventArgs evento, int proximaTentativa, int ttlMs, CancellationToken cancellationToken)
        {
            if (canalPublicacao is null)
                throw new InvalidOperationException("Canal de publicação RabbitMQ não inicializado.");

            string tipo = ObterTipo(evento);

            Dictionary<string, object?> headers = CopiarHeaders(evento.BasicProperties.Headers);
            headers[HeaderTentativas] = proximaTentativa;
            headers[HeaderTipo] = tipo;

            BasicProperties propriedades = new()
            {
                ContentType = evento.BasicProperties.ContentType,
                DeliveryMode = evento.BasicProperties.DeliveryMode,
                MessageId = evento.BasicProperties.MessageId,
                Type = tipo,
                Expiration = ttlMs.ToString(CultureInfo.InvariantCulture),
                Headers = headers
            };

            await canalPublicacao.BasicPublishAsync(consumidorOptions.RetryExchange, cacheOptions.RoutingKeyRetry, mandatory: false, basicProperties: propriedades, body: evento.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        private static int ObterTTLRetry(int tentativa) =>
            tentativa switch
            {
                1 => 30_000,
                2 => 60_000,
                _ => 300_000
            };

        private static string ObterTipo(BasicDeliverEventArgs evento) =>
            evento.BasicProperties.Type ?? ObterHeaderString(evento.BasicProperties.Headers, HeaderTipo) ?? evento.RoutingKey;

        private static string? ObterHeaderString(IDictionary<string, object?>? headers, string chave)
        {
            if (headers is null || !headers.TryGetValue(chave, out object? valor) || valor is null)
                return null;

            return valor switch
            {
                string s => s,
                byte[] bytes => System.Text.Encoding.UTF8.GetString(bytes),
                _ => valor.ToString()
            };
        }

        private static int ObterTentativas(IDictionary<string, object?>? headers)
        {
            if (headers is null || !headers.TryGetValue(HeaderTentativas, out object? valor) || valor is null)
                return 0;

            return valor switch
            {
                int i => i,
                long l => (int)l,
                byte[] bytes when int.TryParse(System.Text.Encoding.UTF8.GetString(bytes), out int parsed) => parsed,
                string s when int.TryParse(s, out int parsed) => parsed,
                _ => 0
            };
        }

        private static Dictionary<string, object?> CopiarHeaders(IDictionary<string, object?>? headers) =>
            headers is null ? [] : new Dictionary<string, object?>(headers);

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (canalConsumo is not null)
            {
                await canalConsumo.CloseAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                await canalConsumo.DisposeAsync().ConfigureAwait(false);
                canalConsumo = null;
            }

            if (canalPublicacao is not null)
            {
                await canalPublicacao.CloseAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                await canalPublicacao.DisposeAsync().ConfigureAwait(false);
                canalPublicacao = null;
            }

            if (conexao is not null)
            {
                await conexao.CloseAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                await conexao.DisposeAsync().ConfigureAwait(false);
                conexao = null;
            }

            await base.StopAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
