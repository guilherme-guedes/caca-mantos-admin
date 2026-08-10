using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Times;

namespace CacaMantos.Admin.API.Features.Times.CriarTime
{
    internal sealed class CriarTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Times, async (
                CriarTimeRequest request,
                CriarTimeHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
