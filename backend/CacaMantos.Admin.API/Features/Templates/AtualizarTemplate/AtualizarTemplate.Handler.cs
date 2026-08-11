using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    internal sealed class AtualizarTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarTemplateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            Template template = await db.Templates.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Template com ID {id} não encontrado.");

            request.ParaEntidade(template);

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTemplateSalvo(template, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Results.Ok(template.ParaResponse());
        }
    }
}
