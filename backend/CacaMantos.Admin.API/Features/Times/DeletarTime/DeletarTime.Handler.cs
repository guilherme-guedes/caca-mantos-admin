using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times.DeletarTime
{
    internal sealed class DeletarTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Time time = await db.Times.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Time com ID {id} não encontrado.");

            db.Times.Remove(time);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Results.NoContent();
        }
    }
}
