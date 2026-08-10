using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Lojas;

namespace CacaMantos.Admin.API.Features.Lojas.ObterLoja
{
    internal sealed class ObterLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.LojaPorId, async (
                Guid id,
                ObterLojaHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
