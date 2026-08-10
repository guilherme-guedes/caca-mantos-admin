using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Dashboard.ObterQuantidadeLojas
{
    internal sealed class ObterQuantidadeLojasEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.QuantidadeLojas, async (
                ObterQuantidadeLojasHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(cancellationToken));
        }
    }

    internal sealed class ObterQuantidadeLojasHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CancellationToken cancellationToken = default)
            => Results.Ok(await db.Lojas.CountAsync(cancellationToken).ConfigureAwait(false));
    }
}
