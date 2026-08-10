using CacaMantos.Admin.API.Common.Endpoints;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    internal sealed class AtualizarTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.TemplatePorId, async (
                Guid id,
                AtualizarTemplateRequest request,
                AtualizarTemplateHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, request, cancellationToken));
        }
    }
}
