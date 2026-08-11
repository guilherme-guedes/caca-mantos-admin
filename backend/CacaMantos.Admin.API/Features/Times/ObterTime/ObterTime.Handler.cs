using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Times.ObterTime
{
    internal sealed class ObterTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            TimeResponse response = await db.Times.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Time com ID {id} não encontrado.");

            return Results.Ok(response);
        }
    }
}
