using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas.DeletarLoja
{
    internal sealed class DeletarLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Loja loja = await db.Lojas.FirstOrDefaultAsync(l => l.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Loja com ID {id} não encontrada.");

            db.Lojas.Remove(loja);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Results.NoContent();
        }
    }
}
