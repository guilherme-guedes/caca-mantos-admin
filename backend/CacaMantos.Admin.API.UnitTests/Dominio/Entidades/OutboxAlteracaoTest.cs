using System.Text.Json;
using System.Text.Json.Serialization;
using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Dominio.Entidades
{
    public class OutboxAlteracaoTest
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles
        };

        [Fact]
        public void Deve_Criar_Outbox_Para_Loja_Salva()
        {
            Guid idLoja = Guid.NewGuid();
            Loja loja = new()
            {
                Id = idLoja,
                Nome = "Loja 1",
                Identificador = "loja-1"
            };

            OutboxAlteracao alteracao = OutboxAlteracao.ParaLojaSalva(loja, idLoja);

            alteracao.Tipo.ShouldBe(OutboxAlteracao.TipoLojaSalva);
            alteracao.IdAgregado.ShouldBe(idLoja);
            alteracao.PublicadoEm.ShouldBeNull();
            alteracao.Tentativas.ShouldBe(0);
            alteracao.CriadoEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));
            alteracao.DisponivelEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));

            Loja? payload = JsonSerializer.Deserialize<Loja>(alteracao.Payload, JsonOptions);
            payload.ShouldNotBeNull();
            payload!.Id.ShouldBe(idLoja);
            payload.Nome.ShouldBe("Loja 1");
        }

        [Fact]
        public void Deve_Criar_Outbox_Para_Time_Salvo()
        {
            Guid idTime = Guid.NewGuid();
            Time time = new()
            {
                Id = idTime,
                Nome = "Time 1",
                Identificador = "time-1",
                NomeBusca = "busca"
            };

            OutboxAlteracao alteracao = OutboxAlteracao.ParaTimeSalvo(time, idTime);

            alteracao.Tipo.ShouldBe(OutboxAlteracao.TipoTimeSalvo);
            alteracao.IdAgregado.ShouldBe(idTime);
            alteracao.PublicadoEm.ShouldBeNull();
            alteracao.Tentativas.ShouldBe(0);
            alteracao.CriadoEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));
            alteracao.DisponivelEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));

            Time? payload = JsonSerializer.Deserialize<Time>(alteracao.Payload, JsonOptions);
            payload.ShouldNotBeNull();
            payload!.Id.ShouldBe(idTime);
            payload.Nome.ShouldBe("Time 1");
        }

        [Fact]
        public void Deve_Criar_Outbox_Para_Template_Salvo()
        {
            Guid idTemplate = Guid.NewGuid();
            Template template = new()
            {
                Id = idTemplate,
                Nome = "Template 1"
            };

            OutboxAlteracao alteracao = OutboxAlteracao.ParaTemplateSalvo(template, idTemplate);

            alteracao.Tipo.ShouldBe(OutboxAlteracao.TipoTemplateSalvo);
            alteracao.IdAgregado.ShouldBe(idTemplate);
            alteracao.PublicadoEm.ShouldBeNull();
            alteracao.Tentativas.ShouldBe(0);
            alteracao.CriadoEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));
            alteracao.DisponivelEm.ShouldBeInRange(DateTime.UtcNow.AddSeconds(-2), DateTime.UtcNow.AddSeconds(2));

            Template? payload = JsonSerializer.Deserialize<Template>(alteracao.Payload, JsonOptions);
            payload.ShouldNotBeNull();
            payload!.Id.ShouldBe(idTemplate);
            payload.Nome.ShouldBe("Template 1");
        }
    }
}
