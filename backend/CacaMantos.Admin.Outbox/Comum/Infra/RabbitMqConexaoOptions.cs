namespace CacaMantos.Admin.Outbox.Comum.Infra
{
    public class RabbitMqConexaoOptions
    {
        public required string Host { get; set; }
        public int Port { get; set; } = 5672;
        public required string Usuario { get; set; }
        public required string Senha { get; set; }
        public string VirtualHost { get; set; } = "/";

        public Uri MontarUri()
        {
            string vhost = VirtualHost.StartsWith('/') ? VirtualHost : $"/{VirtualHost}";
            return new Uri($"amqp://{Uri.EscapeDataString(Usuario)}:{Uri.EscapeDataString(Senha)}@{Host}:{Port}{vhost}");
        }
    }
}
