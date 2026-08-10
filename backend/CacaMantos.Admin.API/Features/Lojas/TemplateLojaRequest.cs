namespace CacaMantos.Admin.API.Features.Lojas
{
    public sealed record TemplateLojaRequest(
        int? Id,
        string IdTemplate,
        string Site,
        string UrlBuscaTime,
        bool Ativo,
        int Versao);
}
