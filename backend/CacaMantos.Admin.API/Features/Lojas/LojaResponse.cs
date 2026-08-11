using System.Collections.ObjectModel;
using CacaMantos.Admin.API.Common.DTO;

namespace CacaMantos.Admin.API.Features.Lojas
{
    public sealed record TemplateResumoDTO(string Id, string Nome);

    public sealed record TemplateLojaResponse(
        int Id,
        string IdLoja,
        string IdTemplate,
        string Site,
        string UrlBuscaTime,
        bool Ativo,
        int Versao,
        TemplateResumoDTO? Template);

    public sealed record LojaResponse(
        string Id,
        string Nome,
        string Identificador,
        bool Parceira,
        bool Ativa,
        ReadOnlyCollection<TimeResumidoDTO> Times,
        ReadOnlyCollection<TemplateLojaResponse> Templates);
}
