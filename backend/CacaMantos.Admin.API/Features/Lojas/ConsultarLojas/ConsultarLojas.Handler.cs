using CacaMantos.Admin.API.Common.DTO;
using Microsoft.EntityFrameworkCore;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Lojas.ConsultarLojas
{
    internal sealed class ConsultarLojasHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(ConsultarLojasRequest request, CancellationToken cancellationToken = default)
        {
            int pagina = request.Pagina is null or < 1 ? 1 : request.Pagina.Value;
            int quantidade = request.Quantidade is null or < 1 ? 10 : request.Quantidade.Value;

            IQueryable<Loja> query = db.Lojas.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Trecho))
            {
                string trechoLike = $"%{request.Trecho}%";
                query = query.Where(l => EF.Functions.ILike(l.Nome, trechoLike) || EF.Functions.ILike(l.Identificador, trechoLike));
            }

            if (request.Parceira.HasValue)
                query = query.Where(l => l.Parceira == request.Parceira.Value);
            if (request.Ativa.HasValue)
                query = query.Where(l => l.Ativa == request.Ativa.Value);

            int total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
            List<Loja> itens = await query.OrderBy(l => l.Nome)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(new PaginaDTO<LojaResponse>(pagina, quantidade, total, itens.Select(l => l.ParaResponse()).ToList()));
        }
    }
}
