using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using CacaMantos.Admin.API.Features.Times.AtualizarTime;
using CacaMantos.Admin.API.Features.Times.CriarTime;
using Shouldly;

namespace CacaMantos.Admin.API.IntegrationTests.Features.Times
{
    [Collection("IntegrationTests")]
    public class TimesEndpointTest
    {
        private readonly HttpClient _client;

        private static readonly Guid FluminenseId = Guid.Parse("6e6e5b37-dbc6-4d9c-8a1a-919ad93e978a");

        public TimesEndpointTest(WebApplicationTestFactory factory)
        {
            ArgumentNullException.ThrowIfNull(factory);
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Deve_Consultar_Times()
        {
            HttpResponseMessage response = await _client.GetAsync("/times");

            response.EnsureSuccessStatusCode();

            JsonNode? pagina = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            pagina.ShouldNotBeNull();
            pagina!["quantidadeTotal"]!.GetValue<int>().ShouldBeGreaterThanOrEqualTo(2);
            pagina["itens"]!.AsArray().Any(t => t!["identificador"]!.GetValue<string>() == "fluminense-rj").ShouldBeTrue();
        }

        [Fact]
        public async Task Deve_Obter_Time()
        {
            HttpResponseMessage response = await _client.GetAsync($"/times/{FluminenseId}");

            response.EnsureSuccessStatusCode();

            JsonNode? time = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            time.ShouldNotBeNull();
            time!["nome"]!.GetValue<string>().ShouldBe("Fluminense");
            time["identificador"]!.GetValue<string>().ShouldBe("fluminense-rj");
        }

        [Fact]
        public async Task Deve_Criar_Time()
        {
            string identificador = $"time-{Guid.NewGuid():N}"[..20];
            CriarTimeRequest request = new(
                "Time Integração",
                identificador,
                "integracao",
                [],
                false,
                true,
                true,
                [],
                null);

            HttpResponseMessage response = await _client.PostAsJsonAsync("/times", request);
            response.EnsureSuccessStatusCode();

            JsonNode? time = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            time.ShouldNotBeNull();
            time!["nome"]!.GetValue<string>().ShouldBe("Time Integração");
            time["identificador"]!.GetValue<string>().ShouldBe(identificador);

            await _client.DeleteAsync($"/times/{time["id"]!.GetValue<string>()}");
        }

        [Fact]
        public async Task Deve_Atualizar_Time()
        {
            string identificador = $"time-{Guid.NewGuid():N}"[..20];
            CriarTimeRequest criarRequest = new(
                "Time Integração",
                identificador,
                "integracao",
                [],
                false,
                true,
                true,
                [],
                null);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/times", criarRequest);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? time = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            time.ShouldNotBeNull();
            string id = time!["id"]!.GetValue<string>();

            try
            {
                AtualizarTimeRequest atualizarRequest = new(
                    "Time Integração Atualizado",
                    identificador,
                    "integracao-atualizada",
                    [],
                    true,
                    false,
                    true,
                    [],
                    null);

                HttpResponseMessage atualizarResponse = await _client.PutAsJsonAsync($"/times/{id}", atualizarRequest);
                atualizarResponse.EnsureSuccessStatusCode();

                JsonNode? timeAtualizado = JsonNode.Parse(await atualizarResponse.Content.ReadAsStringAsync());
                timeAtualizado.ShouldNotBeNull();
                timeAtualizado!["nome"]!.GetValue<string>().ShouldBe("Time Integração Atualizado");
                timeAtualizado["nomeBusca"]!.GetValue<string>().ShouldBe("integracao-atualizada");
                timeAtualizado["destaque"]!.GetValue<bool>().ShouldBeTrue();
                timeAtualizado["ativo"]!.GetValue<bool>().ShouldBeFalse();
            }
            finally
            {
                await _client.DeleteAsync($"/times/{id}");
            }
        }

        [Fact]
        public async Task Deve_Deletar_Time()
        {
            string identificador = $"time-{Guid.NewGuid():N}"[..20];
            CriarTimeRequest request = new(
                "Time Integração",
                identificador,
                "integracao",
                [],
                false,
                true,
                true,
                [],
                null);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/times", request);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? time = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            time.ShouldNotBeNull();

            HttpResponseMessage deletarResponse = await _client.DeleteAsync($"/times/{time!["id"]!.GetValue<string>()}");

            deletarResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }
    }
}
