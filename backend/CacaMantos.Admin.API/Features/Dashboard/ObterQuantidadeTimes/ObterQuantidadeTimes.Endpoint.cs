using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Dashboard.ObterQuantidadeTimes
{
    internal sealed class ObterQuantidadeTimesEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapGet(RouteConsts.QuantidadeTimes, async (
                ObterQuantidadeTimesHandler handler,
                CancellationToken cancellationToken) => await handler.ExecutarAsync(cancellationToken));
        }
    }

    internal sealed class ObterQuantidadeTimesHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CancellationToken cancellationToken = default)
            => Results.Ok(await db.Times.CountAsync(cancellationToken).ConfigureAwait(false));
    }
}
