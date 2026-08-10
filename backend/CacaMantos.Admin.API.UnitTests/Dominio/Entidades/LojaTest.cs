using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Dominio.Entidades
{
    public class LojaTest
    {
        [Fact]
        public void Deve_Criar_Loja_Com_Propriedades()
        {
            Guid id = Guid.NewGuid();
            Loja loja = new()
            {
                Id = id,
                Nome = "Loja 1",
                Identificador = "loja-1",
                Parceira = true,
                Ativa = true,
                Times = []
            };

            loja.Id.ShouldBe(id);
            loja.Nome.ShouldBe("Loja 1");
            loja.Identificador.ShouldBe("loja-1");
            loja.Parceira.ShouldBeTrue();
            loja.Times.ShouldBeEmpty();
        }
    }
}
