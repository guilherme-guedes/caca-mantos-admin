using CacaMantos.Admin.Core.Infra;
using CacaMantos.Admin.Outbox.Consumidor.Infra.Cache;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache
{
    internal sealed class ProcessadorCacheTimes(
        ContextoBanco contexto,
        ICache cache,
        ILogger<ProcessadorCacheTimes> logger) : IProcessadorCache
    {
        private readonly TimeSpan ExpiracaoCacheTime = TimeSpan.FromDays(7);
        private readonly TimeSpan ExpiracaoCacheTimePesquisa = TimeSpan.FromDays(1);

        public async Task Salvar(ReadOnlyMemory<byte> corpoMensagem, CancellationToken cancellationToken = default)
        {
            var queryTimes = contexto.Times.Include(t => t.Homonimos).Where(t => t.Ativo).AsNoTracking();

            await SalvarCacheTimes(queryTimes, cancellationToken).ConfigureAwait(false);
            await SalvarCacheTimesPesquisa(queryTimes, cancellationToken).ConfigureAwait(false);
        }

        private async Task SalvarCacheTimesPesquisa(IQueryable<Time> queryTimes, CancellationToken cancellationToken)
        {
            var projecaoTimes = queryTimes.Select(qt => new
            {
                qt.Id,
                qt.Identificador,
                qt.Nome,
                qt.Ativo
            });

            await cache.SalvarAsync($"timesPesquisa", projecaoTimes, ExpiracaoCacheTimePesquisa, cancellationToken).ConfigureAwait(false);

            logger.LogInformation("Cache 'timesPesquisa' atualizado");
        }


        private async Task SalvarCacheTimes(IQueryable<Time> queryTimes, CancellationToken cancellationToken)
        {
            var projecaoTimes = queryTimes.Select(qt => new
            {
                qt.Ativo,
                qt.Id,
                qt.Nome,
                qt.NomeBusca,
                qt.Identificador,
                qt.Destaque,
                qt.Principal,
                qt.Termos,
                Homonimos = qt.Homonimos.Select(th => th.Id)
            });

            await cache.SalvarAsync($"times", projecaoTimes, ExpiracaoCacheTime, cancellationToken).ConfigureAwait(false);

            logger.LogInformation("Cache 'times' atualizados.");
        }
    }
}
