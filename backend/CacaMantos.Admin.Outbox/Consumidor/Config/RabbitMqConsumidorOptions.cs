using CacaMantos.Admin.Outbox.Comum.Infra;

namespace CacaMantos.Admin.Outbox.Consumidor.Config
{
    public sealed class RabbitMqConsumidorOptions : RabbitMqConexaoOptions
    {
        public const string Secao = "RabbitMq:Consumidor";

        public required string RetryExchange { get; set; }
        public int MaxTentativas { get; set; } = 3;
        public required RabbitMqConsumidorDestinoOptions Cache { get; set; }
        public required RabbitMqConsumidorDestinoOptions Scrapper { get; set; }
        public required RabbitMqConsumidorDestinoOptions Website { get; set; }
    }

    public sealed class RabbitMqConsumidorDestinoOptions
    {
        public required string Fila { get; set; }
        public required string RoutingKeyRetry { get; set; }
    }
}
