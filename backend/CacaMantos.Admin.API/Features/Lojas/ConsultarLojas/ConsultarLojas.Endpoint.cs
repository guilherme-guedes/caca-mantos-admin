using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Lojas;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Lojas.ConsultarLojas
{
    internal sealed class ConsultarLojasEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.Lojas, async (
                [AsParameters] ConsultarLojasRequest request,
                ConsultarLojasHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
