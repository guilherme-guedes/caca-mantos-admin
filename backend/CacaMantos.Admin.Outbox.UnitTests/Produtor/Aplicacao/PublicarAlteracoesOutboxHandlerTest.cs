using CacaMantos.Admin.Outbox.Produtor.Aplicacao;
using Shouldly;

namespace CacaMantos.Admin.Outbox.UnitTests.Produtor.Aplicacao
{
    public class PublicarAlteracoesOutboxHandlerTest
    {
        [Theory]
        [InlineData(0, 5)]
        [InlineData(1, 10)]
        [InlineData(2, 20)]
        [InlineData(3, 40)]
        [InlineData(4, 80)]
        [InlineData(5, 160)]
        [InlineData(6, 300)]
        [InlineData(7, 300)]
        public void Deve_Calcular_Backoff_Segundos(int tentativas, int esperado)
        {
            PublicarAlteracoesOutboxHandler.CalcularBackoffSegundos(tentativas).ShouldBe(esperado);
        }
    }
}
