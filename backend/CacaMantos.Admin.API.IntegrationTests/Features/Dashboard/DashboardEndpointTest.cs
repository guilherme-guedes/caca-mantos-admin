using System.Globalization;
using Shouldly;

namespace CacaMantos.Admin.API.IntegrationTests.Features.Dashboard
{
    public class DashboardEndpointTest : IClassFixture<WebApplicationTestFactory>
    {
        private readonly HttpClient _client;

        public DashboardEndpointTest(WebApplicationTestFactory factory)
        {
            ArgumentNullException.ThrowIfNull(factory);
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Deve_Obter_QuantidadeTimes()
        {
            var response = await _client.GetAsync("/dashboard/quantidade-times");

            response.EnsureSuccessStatusCode();

            var qtdTimes = Int32.Parse(await response.Content.ReadAsStringAsync(), CultureInfo.InvariantCulture);
            qtdTimes.ShouldBe(2);
        }
        

        [Fact]
        public async Task Deve_Obter_QuantidadeLojas()
        {
            var response = await _client.GetAsync("/dashboard/quantidade-lojas");

            response.EnsureSuccessStatusCode();

            var qtdTimes = Int32.Parse(await response.Content.ReadAsStringAsync(), CultureInfo.InvariantCulture);
            qtdTimes.ShouldBe(2);
        }
    }
}