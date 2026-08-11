using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times.CriarTime
{
    internal sealed class CriarTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarTimeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            Guid id = Guid.NewGuid();
            List<Guid> idsHomonimos = ParseIds(request.Homonimos);
            Time time = request.ParaEntidade(id);

            await db.Times.AddAsync(time, cancellationToken).ConfigureAwait(false);
            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTimeSalvo(time, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            if (idsHomonimos.Count > 0)
            {
                List<Time> homonimos = await db.Times.Where(t => idsHomonimos.Contains(t.Id)).ToListAsync(cancellationToken).ConfigureAwait(false);
                foreach (Time homonimo in homonimos)
                    homonimo.IdTimePrincipal = id;
                await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            }

            TimeResponse? response = await db.Times.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false);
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
