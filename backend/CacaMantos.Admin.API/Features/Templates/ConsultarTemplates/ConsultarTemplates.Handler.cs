using CacaMantos.Admin.API.Common.DTO;
using Microsoft.EntityFrameworkCore;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Templates.ConsultarTemplates
{
    internal sealed class ConsultarTemplatesHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(ConsultarTemplatesRequest request, CancellationToken cancellationToken = default)
        {
            int pagina = request.Pagina is null or < 1 ? 1 : request.Pagina.Value;
            int quantidade = request.Quantidade is null or < 1 ? 10 : request.Quantidade.Value;

            IQueryable<Template> query = db.Templates.AsNoTracking();
            int total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
            List<Template> itens = await query.OrderBy(t => t.Nome)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(new PaginaDTO<TemplateResponse>(pagina, quantidade, total, itens.Select(t => t.ParaResponse()).ToList()));
        }
    }
}
