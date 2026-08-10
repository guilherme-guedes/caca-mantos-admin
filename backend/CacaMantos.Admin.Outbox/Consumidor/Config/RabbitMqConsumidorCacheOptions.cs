using CacaMantos.Admin.Outbox.Comum.Infra;

namespace CacaMantos.Admin.Outbox.Consumidor.Config
{
    public sealed class RabbitMqConsumidorCacheOptions : RabbitMqConexaoOptions
    {
        public const string Secao = "RabbitMq:ConsumidorCache";

        public required string Fila { get; set; }
        public required string RetryExchange { get; set; }
        public required string RoutingKeyRetry { get; set; }
        public int MaxTentativas { get; set; } = 3;
    }
}
