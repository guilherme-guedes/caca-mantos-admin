namespace CacaMantos.Admin.Core.Dominio.Pesquisas
{
    public record PesquisaPaginada
    {
        public int Pagina { get; init; }
        public int TamanhoPagina { get; init; }

        public PesquisaPaginada(int pagina = 1, int tamanhoPagina = 5)
        {
            Pagina = pagina < 1 ? 1 : pagina;
            TamanhoPagina = tamanhoPagina < 1 ? 5 : tamanhoPagina;
        }
    }
}
