using Microsoft.EntityFrameworkCore.Storage;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Templates.CriarTemplate
{
    internal sealed class CriarTemplateHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarTemplateRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            Template template = request.ParaEntidade();

            await using IDbContextTransaction transaction =
                await db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);

            await db.Templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTemplateSalvo(template, template.Id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            return Results.Ok(template.ParaResponse());
        }
    }
}
