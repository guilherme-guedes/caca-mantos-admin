using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times.ObterTime
{
    internal sealed class ObterTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Time time = await db.Times
                .AsNoTracking()
                .Include(t => t.Homonimos)
                .Include(t => t.TimePrincipal)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Time com ID {id} não encontrado.");

            return Results.Ok(time.ParaResponse());
        }
    }
}
