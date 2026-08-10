namespace CacaMantos.Admin.Outbox.Consumidor.Config
{
    public sealed class RedisOptions
    {
        public const string Secao = "Redis";

        public required string ConnectionString { get; set; }
    }
}
