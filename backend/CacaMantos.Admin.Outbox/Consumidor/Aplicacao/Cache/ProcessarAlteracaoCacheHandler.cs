using CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache;

namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao
{
    internal sealed class ProcessarAlteracaoCacheHandler(
        IReadOnlyDictionary<string, IProcessadorCache> processadores,
        ILogger<ProcessarAlteracaoCacheHandler> logger)
    {
        public async Task ExecutarAsync(string tipo, ReadOnlyMemory<byte> corpo, int tentativas = 0, CancellationToken cancellationToken = default)
        {
            if (processadores.TryGetValue(tipo, out var processador))
            {
                await processador.Salvar(corpo, cancellationToken).ConfigureAwait(false);
                return;
            }

            if (tentativas > 0)
                throw new InvalidOperationException($"Tipo {tipo} inválido para mensagem em retry.");

            logger.LogDebug("Tipo {Tipo} ignorado pelo projetor cache.", tipo);
        }
    }
}
