using System.Collections.ObjectModel;

namespace CacaMantos.Admin.API.Features.Templates
{
    public sealed record SeletorDTO(string Tipo, string Expressao, int Prioridade);

    public sealed record TemplateResponse(
        string Id,
        string Nome,
        ReadOnlyCollection<SeletorDTO> SeletoresPaginacao,
        ReadOnlyCollection<SeletorDTO> SeletoresGrupoProdutos,
        ReadOnlyCollection<SeletorDTO> SeletoresTitulo,
        ReadOnlyCollection<SeletorDTO> SeletoresUrl,
        ReadOnlyCollection<SeletorDTO> SeletoresImagem,
        ReadOnlyCollection<SeletorDTO> SeletoresPreco,
        ReadOnlyCollection<SeletorDTO> SeletoresProdutoIndisponivel,
        ReadOnlyCollection<SeletorDTO> SeletoresSemResultados,
        ReadOnlyCollection<SeletorDTO> SeletoresSemProximaPagina);
}
