namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    public sealed record AtualizarLojaRequest(
        string Nome,
        string Identificador,
        bool Parceira,
        bool Ativa,
        IList<string> Times,
        IList<TemplateLojaRequest> Templates);
}
