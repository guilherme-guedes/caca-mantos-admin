using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Features.Lojas;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    internal sealed class CriarLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Lojas, async (
                CriarLojaRequest request,
                CriarLojaHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(request, cancellationToken));
        }
    }
}
