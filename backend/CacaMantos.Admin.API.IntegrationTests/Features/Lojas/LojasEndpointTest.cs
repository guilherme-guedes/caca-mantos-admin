using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using CacaMantos.Admin.API.Features.Lojas.AtualizarLoja;
using CacaMantos.Admin.API.Features.Lojas.CriarLoja;
using Shouldly;

namespace CacaMantos.Admin.API.IntegrationTests.Features.Lojas
{
    [Collection("IntegrationTests")]
    public class LojasEndpointTest
    {
        private readonly HttpClient _client;

        private static readonly Guid FluminenseId = Guid.Parse("6e6e5b37-dbc6-4d9c-8a1a-919ad93e978a");
        private static readonly Guid FutClassicsId = Guid.Parse("5cf0ddff-8127-44b7-aefd-846314423575");

        public LojasEndpointTest(WebApplicationTestFactory factory)
        {
            ArgumentNullException.ThrowIfNull(factory);
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Deve_Consultar_Lojas()
        {
            HttpResponseMessage response = await _client.GetAsync("/lojas");

            response.EnsureSuccessStatusCode();

            JsonNode? pagina = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            pagina.ShouldNotBeNull();
            pagina!["quantidadeTotal"]!.GetValue<int>().ShouldBeGreaterThanOrEqualTo(2);
            pagina["itens"]!.AsArray().Any(l => l!["identificador"]!.GetValue<string>() == "fut-classics").ShouldBeTrue();
        }

        [Fact]
        public async Task Deve_Obter_Loja()
        {
            HttpResponseMessage response = await _client.GetAsync($"/lojas/{FutClassicsId}");

            response.EnsureSuccessStatusCode();

            JsonNode? loja = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            loja.ShouldNotBeNull();
            loja!["nome"]!.GetValue<string>().ShouldBe("Fut Classics");
            loja["identificador"]!.GetValue<string>().ShouldBe("fut-classics");
        }

        [Fact]
        public async Task Deve_Criar_Loja()
        {
            string identificador = $"loja-{Guid.NewGuid():N}"[..20];
            CriarLojaRequest request = new(
                "Loja Integração",
                identificador,
                false,
                true,
                [FluminenseId.ToString()],
                []);

            HttpResponseMessage response = await _client.PostAsJsonAsync("/lojas", request);
            response.EnsureSuccessStatusCode();

            JsonNode? loja = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            loja.ShouldNotBeNull();
            loja!["nome"]!.GetValue<string>().ShouldBe("Loja Integração");
            loja["identificador"]!.GetValue<string>().ShouldBe(identificador);
            loja["templates"]!.AsArray().Count.ShouldBe(0);

            await _client.DeleteAsync($"/lojas/{loja["id"]!.GetValue<string>()}");
        }

        [Fact]
        public async Task Deve_Atualizar_Loja()
        {
            string identificador = $"loja-{Guid.NewGuid():N}"[..20];
            CriarLojaRequest criarRequest = new(
                "Loja Integração",
                identificador,
                false,
                true,
                [FluminenseId.ToString()],
                []);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/lojas", criarRequest);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? loja = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            loja.ShouldNotBeNull();
            string id = loja!["id"]!.GetValue<string>();

            try
            {
                AtualizarLojaRequest atualizarRequest = new(
                    "Loja Integração Atualizada",
                    identificador,
                    true,
                    false,
                    [FluminenseId.ToString()],
                    []);

                HttpResponseMessage atualizarResponse = await _client.PutAsJsonAsync($"/lojas/{id}", atualizarRequest);
                atualizarResponse.EnsureSuccessStatusCode();

                JsonNode? lojaAtualizada = JsonNode.Parse(await atualizarResponse.Content.ReadAsStringAsync());
                lojaAtualizada.ShouldNotBeNull();
                lojaAtualizada!["nome"]!.GetValue<string>().ShouldBe("Loja Integração Atualizada");
                lojaAtualizada["parceira"]!.GetValue<bool>().ShouldBeTrue();
                lojaAtualizada["ativa"]!.GetValue<bool>().ShouldBeFalse();
            }
            finally
            {
                await _client.DeleteAsync($"/lojas/{id}");
            }
        }

        [Fact]
        public async Task Deve_Deletar_Loja()
        {
            string identificador = $"loja-{Guid.NewGuid():N}"[..20];
            CriarLojaRequest request = new(
                "Loja Integração",
                identificador,
                false,
                true,
                [FluminenseId.ToString()],
                []);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/lojas", request);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? loja = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            loja.ShouldNotBeNull();

            HttpResponseMessage deletarResponse = await _client.DeleteAsync($"/lojas/{loja!["id"]!.GetValue<string>()}");

            deletarResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }
    }
}
