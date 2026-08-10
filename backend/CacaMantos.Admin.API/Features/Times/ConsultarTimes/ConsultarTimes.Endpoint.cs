using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Times;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Times.ConsultarTimes
{
    internal sealed class ConsultarTimesEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.Times, async (
                [AsParameters] ConsultarTimesRequest request,
                ConsultarTimesHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
