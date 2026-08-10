namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class Loja : EntidadeBase
    {
        public required string Nome { get; set; }
        public required string Identificador { get; set; }
        public bool Parceira { get; set; }
        public bool Ativa { get; set; } = true;
        public IList<Time> Times { get; set; } = [];
        public IList<TemplateLoja> Templates { get; set; } = [];

        public Template? TemplateVigente()
        {
            if (Templates is null)
                return null;

            return Templates.Where(t => t.Ativo).OrderByDescending(t => t.Versao).FirstOrDefault()?.Template;            
        }
    }
}
