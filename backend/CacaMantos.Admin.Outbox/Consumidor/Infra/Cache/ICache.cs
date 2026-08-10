namespace CacaMantos.Admin.Outbox.Consumidor.Infra.Cache
{
    internal interface ICache
    {
        Task SalvarAsync<T>(string chave, T entidade, TimeSpan? expiration, CancellationToken cancellationToken = default);
    }
}
