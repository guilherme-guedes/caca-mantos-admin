namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class Usuario
    {
        public int Id { get; set; }
        public required string Login { get; set; }
        public required string Senha { get; set; }
    }
}
