namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class TemplateLoja
    {
        public int Id { get; set; }
        public Guid IdLoja { get; set; }
        public Loja? Loja { get; set; }
        public Guid IdTemplate { get; set; }
        public Template? Template { get; set; }
        public required string Site { get; set; }
        public required string UrlBuscaTime { get; set; }
        public bool Ativo { get; set; } = true;
        public int Versao { get; set; } = 1;
    }
}
