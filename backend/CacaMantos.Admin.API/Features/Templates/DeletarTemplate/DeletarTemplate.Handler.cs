using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Templates.DeletarTemplate
{
    internal sealed class DeletarTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, CancellationToken cancellationToken = default)
        {
            Template template = await db.Templates.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Template com ID {id} não encontrado.");

            bool emUso = await db.TemplatesLojas.AnyAsync(t => t.IdTemplate == id, cancellationToken).ConfigureAwait(false);
            if (emUso)
                throw new ArgumentException("Não é possível excluir um template em uso por lojas.");

            db.Templates.Remove(template);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Results.NoContent();
        }
    }
}
