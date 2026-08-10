using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Common.Utils;
using Microsoft.EntityFrameworkCore;
using CacaMantos.Admin.Core.Infra;

namespace CacaMantos.Admin.API.Features.Times.CriarTime
{
    internal sealed class CriarTimeHandler(ContextoBanco db)
    {
        public async Task<IResult> ExecutarAsync(CriarTimeRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            string? erro = Validar(request.Nome, request.Identificador, request.NomeBusca, request.Principal, request.TimePrincipal, request.Homonimos);
            if (erro is not null)
                return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, erro));

            Guid id = Guid.NewGuid();
            Guid? idPrincipal = ParseGuid(request.TimePrincipal);
            List<Guid> idsHomonimos = ParseIds(request.Homonimos);

            Time time = new()
            {
                Id = id,
                Nome = request.Nome.Trim(),
                Identificador = request.Identificador.Trim(),
                NomeBusca = request.NomeBusca.Trim(),
                Termos = request.Termos?.ToList() ?? [],
                Destaque = request.Destaque,
                Ativo = request.Ativo,
                Principal = request.Principal,
                IdTimePrincipal = idPrincipal
            };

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

            Time criado = await db.Times.AsNoTracking()
                .Include(t => t.Homonimos)
                .Include(t => t.TimePrincipal)
                .FirstAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return Results.Ok(criado.ParaResponse());
        }

        internal static string? Validar(string nome, string identificador, string nomeBusca, bool principal, string? timePrincipal, IList<string>? homonimos)
        {
            if (string.IsNullOrWhiteSpace(nome))
                return "O nome do time é obrigatório";
            if (nome.Length > 50)
                return "O nome do time deve ter no máximo 50 caracteres";
            if (string.IsNullOrWhiteSpace(identificador))
                return "O identificador do time é obrigatório";
            if (identificador.Length > 40)
                return "O identificador do time deve ter no máximo 40 caracteres";
            if (string.IsNullOrWhiteSpace(nomeBusca))
                return "O nome de busca do time é obrigatório";
            if (nomeBusca.Length > 40)
                return "O nome de busca do time deve ter no máximo 40 caracteres";
            if (principal && !string.IsNullOrWhiteSpace(timePrincipal))
                return "Não é possível definir um time principal para um time que é principal";
            if (!principal && CollectionsUtils.IsNotNullOrEmpty(homonimos))
                return "Não é possível adicionar times homônimos a um time que não é principal";
            return null;
        }

        private static Guid? ParseGuid(string? valor)
            => Guid.TryParse(valor, out Guid id) ? id : null;

        private static List<Guid> ParseIds(IList<string>? ids)
        {
            if (ids is null || ids.Count == 0)
                return [];
            return ids.Where(id => Guid.TryParse(id, out _)).Select(Guid.Parse).ToList();
        }
    }
}
