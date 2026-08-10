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

    public static class TemplateResponseMapping
    {
        public static TemplateResponse ParaResponse(this Template template)
        {
            ArgumentNullException.ThrowIfNull(template);

            return new TemplateResponse(
                template.Id.ToString(),
                template.Nome,
                ParaDTOs(template.SeletoresPaginacao),
                ParaDTOs(template.SeletoresGrupoProdutos),
                ParaDTOs(template.SeletoresTitulo),
                ParaDTOs(template.SeletoresUrl),
                ParaDTOs(template.SeletoresImagem),
                ParaDTOs(template.SeletoresPreco),
                ParaDTOs(template.SeletoresProdutoIndisponivel),
                ParaDTOs(template.SeletoresSemResultados),
                ParaDTOs(template.SeletoresSemProximaPagina));
        }

        public static IList<Seletor> ParaDominio(IList<SeletorDTO> seletores)
        {
            if (seletores == null || seletores.Count == 0)
                return [];

            List<Seletor> resultado = [];
            foreach (SeletorDTO dto in seletores)
            {
                TipoSeletor tipo;
                if (Enum.TryParse(dto.Tipo, true, out TipoSeletor parsed))
                    tipo = parsed;
                else if (int.TryParse(dto.Tipo, out int tipoInt) && Enum.IsDefined(typeof(TipoSeletor), tipoInt))
                    tipo = (TipoSeletor)tipoInt;
                else
                    tipo = TipoSeletor.XPath;

                resultado.Add(new Seletor(tipo, dto.Expressao, dto.Prioridade));
            }

            return resultado;
        }

        private static ReadOnlyCollection<SeletorDTO> ParaDTOs(IEnumerable<Seletor> seletores)
            => (seletores ?? []).Select(s => new SeletorDTO(s.Tipo.ToString(), s.Expressao, s.Prioridade)).ToList().AsReadOnly();
    }
}
