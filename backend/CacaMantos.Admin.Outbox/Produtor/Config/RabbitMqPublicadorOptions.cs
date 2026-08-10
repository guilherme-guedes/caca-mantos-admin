using CacaMantos.Admin.Outbox.Comum.Infra;

namespace CacaMantos.Admin.Outbox.Produtor.Config
{
    public sealed class RabbitMqPublicadorOptions : RabbitMqConexaoOptions
    {
        public const string Secao = "RabbitMq:Publicador";

        public required string Exchange { get; set; }
        public required string Dlx { get; set; }
    }
}
