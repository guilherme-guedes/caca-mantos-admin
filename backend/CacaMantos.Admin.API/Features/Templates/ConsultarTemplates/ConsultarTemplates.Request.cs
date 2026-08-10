using CacaMantos.Admin.API.Features.Templates;
using Microsoft.AspNetCore.Mvc;

namespace CacaMantos.Admin.API.Features.Templates.ConsultarTemplates
{
    public sealed record ConsultarTemplatesRequest(
        [FromQuery(Name = "pagina")] int? Pagina,
        [FromQuery(Name = "quantidade")] int? Quantidade);
}
