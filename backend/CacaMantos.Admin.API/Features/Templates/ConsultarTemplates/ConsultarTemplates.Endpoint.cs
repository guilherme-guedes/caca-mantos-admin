using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Templates;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Templates.ConsultarTemplates
{
    internal sealed class ConsultarTemplatesEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.Templates, async (
                [AsParameters] ConsultarTemplatesRequest request,
                ConsultarTemplatesHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
