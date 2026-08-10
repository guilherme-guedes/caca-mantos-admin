using System.Text.Json;
using System.Text.Json.Serialization;

namespace CacaMantos.Admin.Core.Dominio.Entidades
{
    public sealed class OutboxAlteracao
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        public const string TipoLojaSalva = "loja.salva";
        public const string TipoTimeSalvo = "time.salvo";
        public const string TipoTemplateSalvo = "template.salvo";

        public Guid Id { get; set; }
        public required string Tipo { get; set; }
        public Guid IdAgregado { get; set; }
        public required string Payload { get; set; }
        public DateTime CriadoEm { get; set; }
        public DateTime DisponivelEm { get; set; }
        public DateTime? PublicadoEm { get; set; }
        public int Tentativas { get; set; }
        public string? Erro { get; set; }

        public static OutboxAlteracao ParaLojaSalva(Loja loja, Guid idLoja) => ParaEntidadeSalva(loja, idLoja, TipoLojaSalva);
        public static OutboxAlteracao ParaTimeSalvo(Time time, Guid idTime) => ParaEntidadeSalva(time, idTime, TipoTimeSalvo);
        public static OutboxAlteracao ParaTemplateSalvo(Template template, Guid idTemplate) => ParaEntidadeSalva(template, idTemplate, TipoTemplateSalvo);

        private static OutboxAlteracao ParaEntidadeSalva<T>(T entidade, Guid id, string tipo)
        {
            DateTime agora = DateTime.UtcNow;
            return new OutboxAlteracao
            {
                Id = Guid.NewGuid(),
                Tipo = tipo,
                IdAgregado = id,
                Payload = JsonSerializer.Serialize(entidade, JsonOptions),
                CriadoEm = agora,
                DisponivelEm = agora
            };
        }
    }
}
