using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using CacaMantos.Admin.API.Features.Times.CriarTime;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    internal sealed class AtualizarTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarTimeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = CriarTimeHandler.Validar(request.Nome, request.Identificador, request.NomeBusca, request.Principal, request.TimePrincipal, request.Homonimos);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            Time time = await db.Times.FirstOrDefaultAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Time com ID {id} não encontrado.");

            Guid? idPrincipal = Guid.TryParse(request.TimePrincipal, out Guid parsed) ? parsed : null;
            List<Guid> idsHomonimos = CollectionsUtils.IsNullOrEmpty(request.Homonimos)
                ? []
                : request.Homonimos.Where(h => Guid.TryParse(h, out _)).Select(Guid.Parse).ToList();

            time.Nome = request.Nome.Trim();
            time.Identificador = request.Identificador.Trim();
            time.NomeBusca = request.NomeBusca.Trim();
            time.Termos = request.Termos?.ToList() ?? [];
            time.Destaque = request.Destaque;
            time.Ativo = request.Ativo;
            time.Principal = request.Principal;
            time.IdTimePrincipal = idPrincipal;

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

            Time atualizado = await db.Times.AsNoTracking()
                .Include(t => t.Homonimos)
                .Include(t => t.TimePrincipal)
                .FirstAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(atualizado.ParaResponse());
        }
    }
}
