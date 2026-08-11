using System.Collections.ObjectModel;
using CacaMantos.Admin.API.Common.DTO;
using CacaMantos.Admin.API.Features.Times.AtualizarTime;
using CacaMantos.Admin.API.Features.Times.CriarTime;
using Microsoft.EntityFrameworkCore;

namespace CacaMantos.Admin.API.Features.Times
{
    internal static class TimeMappings
    {
        public static Time ParaEntidade(this CriarTimeRequest request, Guid id)
        {
            ArgumentNullException.ThrowIfNull(request);

            return new Time
            {
                Id = id,
                Nome = request.Nome.Trim(),
                Identificador = request.Identificador.Trim(),
                NomeBusca = request.NomeBusca.Trim(),
                Termos = request.Termos?.ToList() ?? [],
                Destaque = request.Destaque,
                Ativo = request.Ativo,
                Principal = request.Principal,
                IdTimePrincipal = ParseGuid(request.TimePrincipal)
            };
        }

        public static Time ParaEntidade(this AtualizarTimeRequest request, Time time)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(time);

            time.Nome = request.Nome.Trim();
            time.Identificador = request.Identificador.Trim();
            time.NomeBusca = request.NomeBusca.Trim();
            time.Termos = request.Termos?.ToList() ?? [];
            time.Destaque = request.Destaque;
            time.Ativo = request.Ativo;
            time.Principal = request.Principal;
            time.IdTimePrincipal = ParseGuid(request.TimePrincipal);
            return time;
        }

        public static TimeResponse ParaResponse(this Time time)
        {
            ArgumentNullException.ThrowIfNull(time);

            ReadOnlyCollection<TimeResumidoDTO> homonimos = (time.Homonimos ?? [])
                .Select(h => new TimeResumidoDTO(h.Id.ToString(), h.Identificador))
                .ToList()
                .AsReadOnly();

            TimeResumidoDTO? timePrincipal = time.TimePrincipal is null
                ? null
                : new TimeResumidoDTO(time.TimePrincipal.Id.ToString(), time.TimePrincipal.Identificador);

            return new TimeResponse(
                time.Id.ToString(),
                time.Nome,
                time.Identificador,
                time.NomeBusca,
                (time.Termos ?? []).ToList().AsReadOnly(),
                time.Destaque,
                time.Ativo,
                time.Principal,
                homonimos,
                timePrincipal);
        }

        public static async Task<TimeResponse?> ParaResponseDetalhada(this IQueryable<Time> query, Guid id, CancellationToken cancellationToken = default)
        {
            Time? time = await query.AsNoTracking()
                .Include(t => t.Homonimos)
                .Include(t => t.TimePrincipal)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
                .ConfigureAwait(false);

            return time?.ParaResponse();
        }

        private static Guid? ParseGuid(string? valor)
            => Guid.TryParse(valor, out Guid id) ? id : null;
    }
}
