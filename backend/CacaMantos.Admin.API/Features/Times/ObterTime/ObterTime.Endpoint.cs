using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Times;

namespace CacaMantos.Admin.API.Features.Times.ObterTime
{
    internal sealed class ObterTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.TimePorId, async (
                Guid id,
                ObterTimeHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
