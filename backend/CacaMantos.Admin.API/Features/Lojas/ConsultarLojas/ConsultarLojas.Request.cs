using CacaMantos.Admin.API.Features.Lojas;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Lojas.ConsultarLojas
{
    public sealed record ConsultarLojasRequest(
        [FromQuery(Name = "pagina")] int? Pagina,
        [FromQuery(Name = "quantidade")] int? Quantidade,
        [FromQuery(Name = "trecho")] string? Trecho,
        [FromQuery(Name = "parceira")] bool? Parceira,
        [FromQuery(Name = "ativa")] bool? Ativa);
}
