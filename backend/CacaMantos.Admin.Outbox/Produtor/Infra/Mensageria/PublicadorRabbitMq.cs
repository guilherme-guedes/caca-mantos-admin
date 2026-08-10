using System.Text;
using CacaMantos.Admin.Core.Dominio.Entidades;
using CacaMantos.Admin.Outbox.Produtor.Config;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CacaMantos.Admin.Outbox.Produtor.Infra.Mensageria
{
    internal sealed class PublicadorRabbitMq(IOptions<RabbitMqPublicadorOptions> options, ILogger<PublicadorRabbitMq> logger) : IPublicadorAlteracoes, IHostedService, IAsyncDisposable
    {
        private readonly RabbitMqPublicadorOptions publicadorOptions = options.Value;
        private IConnection? conexao;
        private IChannel? canal;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            ConnectionFactory factory = new() { Uri = publicadorOptions.MontarUri() };
            conexao = await factory.CreateConnectionAsync(cancellationToken).ConfigureAwait(false);
            canal = await conexao.CreateChannelAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

            await canal.ExchangeDeclareAsync(publicadorOptions.Exchange, ExchangeType.Topic, durable: true, cancellationToken: cancellationToken).ConfigureAwait(false);
            await canal.ExchangeDeclareAsync(publicadorOptions.Dlx, ExchangeType.Topic, durable: true, cancellationToken: cancellationToken).ConfigureAwait(false);

            logger.LogInformation("Publicador conectado ao RabbitMQ. Exchange {Exchange}.", publicadorOptions.Exchange);
        }

        public async Task PublicarAsync(OutboxAlteracao alteracao, CancellationToken cancellationToken = default)
        {
            if (canal is null)
                throw new InvalidOperationException("Canal RabbitMQ não inicializado.");

            BasicProperties propriedades = new()
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent,
                MessageId = alteracao.Id.ToString(),
                Type = alteracao.Tipo,
                Headers = new Dictionary<string, object?> { ["id-agregado"] = alteracao.IdAgregado.ToString() }
            };

            ReadOnlyMemory<byte> corpo = Encoding.UTF8.GetBytes(alteracao.Payload);
            await canal.BasicPublishAsync(publicadorOptions.Exchange, alteracao.Tipo, mandatory: false, basicProperties: propriedades, body: corpo, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (canal is not null)
            {
                await canal.CloseAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                await canal.DisposeAsync().ConfigureAwait(false);
                canal = null;
            }

            if (conexao is not null)
            {
                await conexao.CloseAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
                await conexao.DisposeAsync().ConfigureAwait(false);
                conexao = null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            await StopAsync(CancellationToken.None).ConfigureAwait(false);
        }
    }
}
