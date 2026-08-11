using CacaMantos.Admin.API.Common.Utils;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    internal sealed class AtualizarTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarTimeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            Time time = await db.Times.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Time com ID {id} não encontrado.");

            List<Guid> idsHomonimos = CollectionsUtils.IsNullOrEmpty(request.Homonimos)
                ? []
                : request.Homonimos.Where(h => Guid.TryParse(h, out _)).Select(Guid.Parse).ToList();

            request.ParaEntidade(time);

            List<Time> homonimosAtuais = await db.Times.Where(t => t.IdTimePrincipal == id).ToListAsync(cancellationToken).ConfigureAwait(false);
            foreach (Time homonimo in homonimosAtuais)
                homonimo.IdTimePrincipal = null;

            if (idsHomonimos.Count > 0)
            {
                List<Time> novosHomonimos = await db.Times.Where(t => idsHomonimos.Contains(t.Id)).ToListAsync(cancellationToken).ConfigureAwait(false);
                foreach (Time homonimo in novosHomonimos)
                    homonimo.IdTimePrincipal = id;
            }

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaTimeSalvo(time, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            TimeResponse? response = await db.Times.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false);
            return Results.Ok(response);
        }
    }
}
