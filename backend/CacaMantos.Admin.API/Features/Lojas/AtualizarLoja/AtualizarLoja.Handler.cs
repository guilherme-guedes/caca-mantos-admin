using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using CacaMantos.Admin.Core.Infra;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    internal sealed class AtualizarLojaHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(Guid id, AtualizarLojaRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            Loja loja = await db.Lojas
                .Include(l => l.Times)
                .Include(l => l.Templates)
                .FirstOrDefaultAsync(l => l.Id == id, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new KeyNotFoundException($"Loja com ID {id} não encontrada.");

            List<Guid> idsTimes = CollectionsUtils.IsNullOrEmpty(request.Times)
                ? []
                : request.Times.Where(t => Guid.TryParse(t, out _)).Select(Guid.Parse).ToList();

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

            db.TemplatesLojas.RemoveRange(loja.Templates);
            request.ParaEntidade(loja, times);

            await db.OutboxAlteracoes.AddAsync(OutboxAlteracao.ParaLojaSalva(loja, id), cancellationToken).ConfigureAwait(false);
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            LojaResponse? response = await db.Lojas.ParaResponseDetalhada(id, cancellationToken).ConfigureAwait(false);
            return Results.Ok(response);
        }
    }
}
