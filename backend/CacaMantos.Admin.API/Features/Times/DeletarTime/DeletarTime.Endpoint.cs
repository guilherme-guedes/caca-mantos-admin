using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Times;

namespace CacaMantos.Admin.API.Features.Times.DeletarTime
{
    internal sealed class DeletarTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapDelete(RouteConsts.TimePorId, async (
                Guid id,
                DeletarTimeHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
