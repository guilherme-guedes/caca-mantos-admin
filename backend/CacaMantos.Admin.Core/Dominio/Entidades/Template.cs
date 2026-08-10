using CacaMantos.Admin.Core.Dominio.VOs;

namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class Template : EntidadeBase
    {
        public required string Nome { get; set; }
        public IList<Seletor> SeletoresPaginacao { get; set; } = [];
        public IList<Seletor> SeletoresGrupoProdutos { get; set; } = [];
        public IList<Seletor> SeletoresTitulo { get; set; } = [];
        public IList<Seletor> SeletoresUrl { get; set; } = [];
        public IList<Seletor> SeletoresImagem { get; set; } = [];
        public IList<Seletor> SeletoresPreco { get; set; } = [];
        public IList<Seletor> SeletoresProdutoIndisponivel { get; set; } = [];
        public IList<Seletor> SeletoresSemResultados { get; set; } = [];
        public IList<Seletor> SeletoresSemProximaPagina { get; set; } = [];
        public IList<TemplateLoja> TemplatesLoja { get; set; } = [];
    }
}
