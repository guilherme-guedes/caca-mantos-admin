namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class Time : EntidadeBase
    {
        public required string Nome { get; set; }
        public required string Identificador { get; set; }
        public required string NomeBusca { get; set; }
        public IList<string> Termos { get; set; } = [];
        public bool Destaque { get; set; }
        public bool Ativo { get; set; } = true;
        public bool Principal { get; set; } = true;
        public Guid? IdTimePrincipal { get; set; }
        public Time? TimePrincipal { get; set; }
        public IList<Time> Homonimos { get; set; } = [];
        public IList<Loja> Lojas { get; set; } = [];
    }
}
