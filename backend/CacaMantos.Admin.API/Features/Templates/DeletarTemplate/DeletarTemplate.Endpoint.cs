using CacaMantos.Admin.API.Common.Endpoints;

namespace CacaMantos.Admin.API.Features.Templates.DeletarTemplate
{
    internal sealed class DeletarTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapDelete(RouteConsts.TemplatePorId, async (
                Guid id,
                DeletarTemplateHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
