using CacaMantos.Admin.API.Features.Templates;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    public sealed record AtualizarTemplateRequest(
        string Nome,
        IList<SeletorDTO> SeletoresPaginacao,
        IList<SeletorDTO> SeletoresGrupoProdutos,
        IList<SeletorDTO> SeletoresTitulo,
        IList<SeletorDTO> SeletoresUrl,
        IList<SeletorDTO> SeletoresImagem,
        IList<SeletorDTO> SeletoresPreco,
        IList<SeletorDTO> SeletoresProdutoIndisponivel,
        IList<SeletorDTO> SeletoresSemResultados,
        IList<SeletorDTO> SeletoresSemProximaPagina);
}
