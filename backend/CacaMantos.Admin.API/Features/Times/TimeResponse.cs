using System.Collections.ObjectModel;
using CacaMantos.Admin.API.Common.DTO;

namespace CacaMantos.Admin.API.Features.Times
{
    public sealed record TimeResponse(
        string Id,
        string Nome,
        string Identificador,
        string NomeBusca,
        ReadOnlyCollection<string> Termos,
        bool Destaque,
        bool Ativo,
        bool Principal,
        ReadOnlyCollection<TimeResumidoDTO> Homonimos,
        TimeResumidoDTO? TimePrincipal);

    public static class TimeResponseMapping
    {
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
    }
}
