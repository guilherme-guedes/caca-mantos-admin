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

    public static class LojaResponseMapping
    {
        public static LojaResponse ParaResponse(this Loja loja)
        {
            ArgumentNullException.ThrowIfNull(loja);

            ReadOnlyCollection<TimeResumidoDTO> times = (loja.Times ?? [])
                .Select(t => new TimeResumidoDTO(t.Id.ToString(), t.Identificador))
                .ToList()
                .AsReadOnly();

            ReadOnlyCollection<TemplateLojaResponse> templates = (loja.Templates ?? [])
                .Select(ParaTemplateLojaResponse)
                .ToList()
                .AsReadOnly();

            return new LojaResponse(loja.Id.ToString(), loja.Nome, loja.Identificador, loja.Parceira, loja.Ativa, times, templates);
        }

        public static TemplateLojaResponse ParaTemplateLojaResponse(this TemplateLoja templateLoja)
        {
            TemplateResumoDTO? template = templateLoja.Template is null
                ? null
                : new TemplateResumoDTO(templateLoja.Template.Id.ToString(), templateLoja.Template.Nome);

            return new TemplateLojaResponse(
                templateLoja.Id,
                templateLoja.IdLoja.ToString(),
                templateLoja.IdTemplate.ToString(),
                templateLoja.Site,
                templateLoja.UrlBuscaTime,
                templateLoja.Ativo,
                templateLoja.Versao,
                template);
        }
    }
}
