using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas.ObterLoja
{
    internal sealed class ObterLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Loja loja = await db.Lojas.AsNoTracking()
                .Include(l => l.Times)
                .Include(l => l.Templates).ThenInclude(t => t.Template)
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Loja com ID {id} não encontrada.");

            return Results.Ok(loja.ParaResponse());
        }
    }
}
