using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    internal sealed class CriarLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarLojaRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            List<Guid> idsTimes = ParseIds(request.Times);
            List<Time> times = idsTimes.Count == 0
                ? []
                : await db.Times.Where(t => idsTimes.Contains(t.Id)).ToListAsync(cancellationToken).ConfigureAwait(false);

            if (idsTimes.Count != times.Count)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, "Um ou mais times informados não foram encontrados."));

            List<string> idsTemplates = (request.Templates ?? []).Select(t => t.IdTemplate).Distinct().ToList();
            if (idsTemplates.Count > 0)
            {
                int qtd = await db.Templates.CountAsync(t => idsTemplates.Contains(t.Id.ToString()), cancellationToken).ConfigureAwait(false);
                if (qtd != idsTemplates.Count)
                    return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, "Um ou mais templates informados não foram encontrados."));
            }

            Guid id = Guid.NewGuid();
            Loja loja = request.ParaEntidade(id, times);

            await db.Lojas.AddAsync(loja, cancellationToken).ConfigureAwait(false);
            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaLojaSalva(loja, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            LojaResponse? response = await db.Lojas.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false);
            return Results.Ok(response);
        }

        private static List<Guid> ParseIds(IList<string>? ids)
        {
            if (ids is null || ids.Count == 0)
                return [];
            return ids.Where(id => Guid.TryParse(id, out _)).Select(Guid.Parse).ToList();
        }
    }
}
