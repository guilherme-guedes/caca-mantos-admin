using CacaMantos.Admin.API.Common.Endpoints;

namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    internal sealed class AtualizarLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.LojaPorId, async (
                Guid id,
                AtualizarLojaRequest request,
                AtualizarLojaHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(id, request, cancellationToken));
        }
    }
}
