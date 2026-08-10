using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Lojas;

namespace CacaMantos.Admin.API.Features.Lojas.DeletarLoja
{
    internal sealed class DeletarLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapDelete(RouteConsts.LojaPorId, async (
                Guid id,
                DeletarLojaHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, cancellationToken));
        }
    }
}
