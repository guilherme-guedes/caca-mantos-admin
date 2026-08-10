using CacaMantos.Admin.API.Common.DTO;
using Microsoft.EntityFrameworkCore;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Times.ConsultarTimes
{
    internal sealed class ConsultarTimesHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(ConsultarTimesRequest request, CancellationToken cancellationToken = default)
        {
            int pagina = request.Pagina is null or < 1 ? 1 : request.Pagina.Value;
            int quantidade = request.Quantidade is null or < 1 ? 10 : request.Quantidade.Value;

            IQueryable<Time> query = db.Times.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Trecho))
            {
                string trechoLike = $"%{request.Trecho}%";
                query = query.Where(t => EF.Functions.ILike(t.Nome, trechoLike) || EF.Functions.ILike(t.Identificador, trechoLike));
            }

            if (request.Destaque.HasValue)
                query = query.Where(t => t.Destaque == request.Destaque.Value);
            if (request.Ativo.HasValue)
                query = query.Where(t => t.Ativo == request.Ativo.Value);
            if (request.Principal.HasValue)
                query = query.Where(t => t.Principal == request.Principal.Value);

            int total = await query.CountAsync(cancellationToken).ConfigureAwait(false);
            List<Time> itens = await query.OrderBy(t => t.Nome)
                .Skip((pagina - 1) * quantidade)
                .Take(quantidade)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(new PaginaDTO<TimeResponse>(pagina, quantidade, total, itens.Select(t => t.ParaResponse()).ToList()));
        }
    }
}
