using Npgsql;

namespace CacaMantos.Admin.Outbox.Produtor.Config
{
    public sealed class ConnectionStringsOptions
    {
        public const string Secao = "ConnectionStrings";

        public required string BancoDados { get; set; }

        public string NomeBanco => new NpgsqlConnectionStringBuilder(BancoDados).Database ?? string.Empty;
    }
}
