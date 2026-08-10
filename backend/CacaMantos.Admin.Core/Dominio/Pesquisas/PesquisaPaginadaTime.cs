namespace CacaMantos.Admin.Core.Dominio.Pesquisas
{
    public record PesquisaPaginadaTime : PesquisaPaginada
    {
        public string? Trecho { get; init; }
        public bool? Destaque { get; init; }
        public bool? Ativo { get; init; }
        public bool? Principal { get; init; }

        public PesquisaPaginadaTime(int pagina = 1, int tamanhoPagina = 5, string? trecho = null, bool? destaque = null, bool? ativo = null, bool? principal = null)
            : base(pagina, tamanhoPagina)
        {
            Trecho = trecho;
            Destaque = destaque;
            Ativo = ativo;
            Principal = principal;
        }

        public bool TemTrechoInformado() => !string.IsNullOrEmpty(Trecho);
        public bool TemDestaqueInformado() => Destaque.HasValue;
        public bool TemAtivoInformado() => Ativo.HasValue;
        public bool TemPrincipalInformado() => Principal.HasValue;
    }
}
