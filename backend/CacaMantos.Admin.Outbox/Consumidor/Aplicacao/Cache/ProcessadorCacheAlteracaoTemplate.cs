using System.Text.Json;
using System.Text.Json.Serialization;
using CacaMantos.Admin.Core.Infra;
using CacaMantos.Admin.Outbox.Consumidor.Infra.Cache;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.Outbox.Consumidor.Aplicacao.Cache
{
    internal sealed class ProcessadorCacheAlteracaoTemplate(
        ContextoBanco contexto,
        ICache cache,
        ILogger<ProcessadorCacheAlteracaoTemplate> logger) : IProcessadorCache
    {
        private readonly TimeSpan ExpiracaoCacheTemplateLoja = TimeSpan.FromDays(7);
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public async Task Salvar(ReadOnlyMemory<byte> corpoMensagem, CancellationToken cancellationToken = default)
        {
            Template? template = JsonSerializer.Deserialize<Template>(corpoMensagem.Span, JsonOptions);
            if (template is null)
                throw new InvalidOperationException("Payload inválido.");

            var queryLojas = contexto.Lojas
                                        .Include(l => l.Templates)
                                        .Where(l => l.Templates.Any(tl => tl.IdTemplate == template.Id && tl.Ativo))
                                        .AsNoTracking();

            var projecoeslojasTemplate = queryLojas.Select(ql => new
            {
                Loja = ql.Identificador,
                Nome = $"{ql.Identificador}:{template.Nome.ToLowerInvariant()}",
                ql.Templates[0].UrlBuscaTime,
                ql.Templates[0].Site,
                ql.Templates[0].Versao,
                Ativo = true,
                Regras = new
                {
                    template.SeletoresPaginacao,
                    template.SeletoresGrupoProdutos ,
                    template.SeletoresTitulo,
                    template.SeletoresUrl,
                    template.SeletoresImagem,
                    template.SeletoresPreco,
                    template.SeletoresProdutoIndisponivel,
                    template.SeletoresSemResultados,
                    template.SeletoresSemProximaPagina
                }

            });

            foreach (var projecaoLojaTemplate in projecoeslojasTemplate)
                await cache.SalvarAsync($"templates:{projecaoLojaTemplate.Loja}", projecaoLojaTemplate, ExpiracaoCacheTemplateLoja, cancellationToken).ConfigureAwait(false);

            logger.LogInformation("Templates ({}) de lojas} - Caches atualizados.", template.Id);
        }
    }
}
