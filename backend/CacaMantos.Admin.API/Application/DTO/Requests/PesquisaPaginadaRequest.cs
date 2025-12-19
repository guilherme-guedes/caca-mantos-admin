using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Application.DTO
{
    public record PesquisaPaginadaRequest(
        [FromQuery(Name = "pagina")] int? Pagina,
        [FromQuery(Name = "quantidade")] int? TamanhoPagina
    );
}
