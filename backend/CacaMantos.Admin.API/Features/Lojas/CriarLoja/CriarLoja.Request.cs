using CacaMantos.Admin.API.Features.Lojas;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    public sealed record CriarLojaRequest(
        string Nome,
        string Identificador,
        bool Parceira,
        bool Ativa,
        IList<string> Times,
        IList<TemplateLojaRequest> Templates);
}
