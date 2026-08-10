using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Times;

namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    internal sealed class AtualizarTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.TimePorId, async (
                Guid id,
                AtualizarTimeRequest request,
                AtualizarTimeHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, request, cancellationToken));
        }
    }
}
