using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace CacaMantos.Admin.Outbox.Consumidor.Infra.Cache
{
    internal sealed class CacheRedis(IConnectionMultiplexer redis) : ICache
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            PropertyNameCaseInsensitive = true
        };

        public async Task SalvarAsync<T>(string chave, T entidade, TimeSpan? expiration, CancellationToken cancellationToken = default)
        {
            IDatabase db = redis.GetDatabase();


            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            };

            string json = JsonSerializer.Serialize(entidade, JsonOptions);
            await db.StringSetAsync(chave, json).ConfigureAwait(false);
        }
    }
}
