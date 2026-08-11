using CacaMantos.Admin.API.Features.Times;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Times.ConsultarTimes
{
    public sealed record ConsultarTimesRequest(
        [FromQuery(Name = "pagina")] int? Pagina,
        [FromQuery(Name = "quantidade")] int? Quantidade,
        [FromQuery(Name = "trecho")] string? Trecho,
        [FromQuery(Name = "destaque")] bool? Destaque,
        [FromQuery(Name = "ativo")] bool? Ativo,
        [FromQuery(Name = "principal")] bool? Principal);
}
