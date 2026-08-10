using CacaMantos.Admin.API.Common.Endpoints;

namespace CacaMantos.Admin.API.Features.Templates.ObterTemplate
{
    internal sealed class ObterTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.TemplatePorId, async (
                Guid id,
                ObterTemplateHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
