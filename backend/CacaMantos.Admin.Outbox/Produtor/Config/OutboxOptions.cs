namespace CacaMantos.Admin.Outbox.Produtor.Config
{
    public sealed class OutboxOptions
    {
        public const string Secao = "Outbox";

        public int IntervaloSegundos { get; set; } = 5;
        public int TamanhoLote { get; set; } = 50;
    }
}
