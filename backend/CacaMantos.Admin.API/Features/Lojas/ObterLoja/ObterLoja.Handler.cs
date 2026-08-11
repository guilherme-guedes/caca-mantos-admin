using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Lojas.ObterLoja
{
    internal sealed class ObterLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            LojaResponse response = await db.Lojas.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Loja com ID {id} não encontrada.");

            return Results.Ok(response);
        }
    }
}
