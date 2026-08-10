using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Templates.ObterTemplate
{
    internal sealed class ObterTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Template template = await db.Templates.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Template com ID {id} não encontrado.");

            return Results.Ok(template.ParaResponse());
        }
    }
}
