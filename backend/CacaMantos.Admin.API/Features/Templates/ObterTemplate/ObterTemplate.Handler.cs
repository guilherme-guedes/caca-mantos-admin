using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Templates.ObterTemplate
{
    internal sealed class ObterTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            TemplateResponse response = await db.Templates.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Template com ID {id} não encontrado.");

            return Results.Ok(response);
        }
    }
}
