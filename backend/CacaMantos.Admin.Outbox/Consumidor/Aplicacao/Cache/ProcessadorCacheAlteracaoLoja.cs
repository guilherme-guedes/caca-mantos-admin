using System.Text.Json;
using System.Text.Json.Serialization;
using CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache;
using CacaMantos.Admin.Outbox.Consumidor.Infra.Cache;

namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao
{
    internal sealed class ProcessadorCacheAlteracaoLoja(
        ICache cache,
        ILogger<ProcessadorCacheAlteracaoLoja> logger) : IProcessadorCache
    {
        private readonly TimeSpan ExpiracaoCacheLojas = TimeSpan.FromDays(7);
        private readonly TimeSpan ExpiracaoCacheTemplateLoja = TimeSpan.FromDays(7);
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public async Task Salvar(ReadOnlyMemory<byte> corpoMensagem, CancellationToken cancellationToken = default)
        {
            Loja? loja = JsonSerializer.Deserialize<Loja>(corpoMensagem.Span, JsonOptions);
            if (loja is null)
                throw new InvalidOperationException("Payload inválido.");

            await AtualizarCacheLoja(loja, cancellationToken).ConfigureAwait(false);
            await AtualizarCacheTemplateLoja(loja, cancellationToken).ConfigureAwait(false);
        }

        private async Task AtualizarCacheLoja(Loja loja, CancellationToken cancellationToken)
        {
            var chaveLoja = $"lojas:{loja.Identificador}";
            await cache.SalvarAsync(chaveLoja, loja, ExpiracaoCacheLojas, cancellationToken).ConfigureAwait(false);
            logger.LogInformation("Loja: {IdLoja} - Cache atualizado.", loja.Id);
        }

        private async Task AtualizarCacheTemplateLoja(Loja loja, CancellationToken cancellationToken)
        {
            Template? template = loja.TemplateVigente();
            if (template is not null)
            {
                var chaveTemplateLoja = $"templates:{loja.Identificador}";
                await cache.SalvarAsync(chaveTemplateLoja, template, ExpiracaoCacheTemplateLoja, cancellationToken).ConfigureAwait(false);
                logger.LogInformation("Template da loja: {IdLoja} - Cache atualizado.", loja.Id);
            }
        }
    }
}
