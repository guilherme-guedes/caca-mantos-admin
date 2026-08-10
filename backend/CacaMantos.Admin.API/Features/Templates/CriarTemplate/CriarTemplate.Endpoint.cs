using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Templates;

namespace CacaMantos.Admin.API.Features.Templates.CriarTemplate
{
    internal sealed class CriarTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Templates, async (
                CriarTemplateRequest request,
                CriarTemplateHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
