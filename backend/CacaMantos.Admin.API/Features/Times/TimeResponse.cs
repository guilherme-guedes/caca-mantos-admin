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
}
