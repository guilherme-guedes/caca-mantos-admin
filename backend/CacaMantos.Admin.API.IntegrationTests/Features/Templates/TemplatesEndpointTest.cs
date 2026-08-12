using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using CacaMantos.Admin.API.Features.Templates.AtualizarTemplate;
using CacaMantos.Admin.API.Features.Templates.CriarTemplate;
using Shouldly;

namespace CacaMantos.Admin.API.IntegrationTests.Features.Templates
{
    [Collection("IntegrationTests")]
    public class TemplatesEndpointTest
    {
        private readonly HttpClient _client;

        private static readonly Guid TemplatePadraoId = Guid.Parse("7a8b9c0d-1e2f-3a4b-5c6d-7e8f9a0b1c2d");

        public TemplatesEndpointTest(WebApplicationTestFactory factory)
        {
            ArgumentNullException.ThrowIfNull(factory);
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Deve_Consultar_Templates()
        {
            HttpResponseMessage response = await _client.GetAsync("/templates");

            response.EnsureSuccessStatusCode();

            JsonNode? pagina = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            pagina.ShouldNotBeNull();
            pagina!["quantidadeTotal"]!.GetValue<int>().ShouldBeGreaterThanOrEqualTo(1);
            pagina["itens"]!.AsArray().Any(t => t!["nome"]!.GetValue<string>() == "Template Padrão").ShouldBeTrue();
        }

        [Fact]
        public async Task Deve_Obter_Template()
        {
            HttpResponseMessage response = await _client.GetAsync($"/templates/{TemplatePadraoId}");

            response.EnsureSuccessStatusCode();

            JsonNode? template = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            template.ShouldNotBeNull();
            template!["nome"]!.GetValue<string>().ShouldBe("Template Padrão");
        }

        [Fact]
        public async Task Deve_Criar_Template()
        {
            CriarTemplateRequest request = new(
                "Template Integração",
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                []);

            HttpResponseMessage response = await _client.PostAsJsonAsync("/templates", request);
            response.EnsureSuccessStatusCode();

            JsonNode? template = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            template.ShouldNotBeNull();
            template!["nome"]!.GetValue<string>().ShouldBe("Template Integração");

            await _client.DeleteAsync($"/templates/{template["id"]!.GetValue<string>()}");
        }

        [Fact]
        public async Task Deve_Atualizar_Template()
        {
            CriarTemplateRequest criarRequest = new(
                "Template Integração",
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                []);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/templates", criarRequest);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? template = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            template.ShouldNotBeNull();
            string id = template!["id"]!.GetValue<string>();

            try
            {
                AtualizarTemplateRequest atualizarRequest = new(
                    "Template Integração Atualizado",
                    [],
                    [],
                    [],
                    [],
                    [],
                    [],
                    [],
                    [],
                    []);

                HttpResponseMessage atualizarResponse = await _client.PutAsJsonAsync($"/templates/{id}", atualizarRequest);
                atualizarResponse.EnsureSuccessStatusCode();

                JsonNode? templateAtualizado = JsonNode.Parse(await atualizarResponse.Content.ReadAsStringAsync());
                templateAtualizado.ShouldNotBeNull();
                templateAtualizado!["nome"]!.GetValue<string>().ShouldBe("Template Integração Atualizado");
            }
            finally
            {
                await _client.DeleteAsync($"/templates/{id}");
            }
        }

        [Fact]
        public async Task Deve_Deletar_Template()
        {
            CriarTemplateRequest request = new(
                "Template Integração",
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                []);

            HttpResponseMessage criarResponse = await _client.PostAsJsonAsync("/templates", request);
            criarResponse.EnsureSuccessStatusCode();
            JsonNode? template = JsonNode.Parse(await criarResponse.Content.ReadAsStringAsync());
            template.ShouldNotBeNull();

            HttpResponseMessage deletarResponse = await _client.DeleteAsync($"/templates/{template!["id"]!.GetValue<string>()}");

            deletarResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        }
    }
}
