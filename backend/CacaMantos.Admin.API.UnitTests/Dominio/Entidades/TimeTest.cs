using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Dominio.Entidades;

public class TimeTest
{
    [Fact]
    public void Deve_Criar_Time_Com_Propriedades()
    {
        Guid id = Guid.NewGuid();
        Time time = new()
        {
            Id = id,
            Nome = "Fluminense",
            Identificador = "fluminense-rj",
            NomeBusca = "fluminense",
            Termos = ["flu", "tricolor"],
            Destaque = true,
            Ativo = true,
            Principal = true
        };

        time.Id.ShouldBe(id);
        time.Nome.ShouldBe("Fluminense");
        time.Identificador.ShouldBe("fluminense-rj");
        time.Termos.Count.ShouldBe(2);
        time.Destaque.ShouldBeTrue();
    }
}
