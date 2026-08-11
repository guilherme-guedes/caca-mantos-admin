using CacaMantos.Admin.API.Features.Times.AtualizarTime;
using CacaMantos.Admin.API.Features.Times.CriarTime;
using FluentValidation.Results;
using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Features.Times
{
    public class CriarTimeValidatorTest
    {
        private readonly CriarTimeValidator validator = new();

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do time é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Maior_Que_50()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = new string('a', 51) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do time deve ter no máximo 50 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Identificador_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Identificador = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O identificador do time é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Identificador_Maior_Que_40()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Identificador = new string('a', 41) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O identificador do time deve ter no máximo 40 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_NomeBusca_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { NomeBusca = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome de busca do time é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_NomeBusca_Maior_Que_40()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { NomeBusca = new string('a', 41) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome de busca do time deve ter no máximo 40 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Time_Principal_Com_TimePrincipal()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { TimePrincipal = "time-principal" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("Não é possível definir um time principal para um time que é principal");
        }

        [Fact]
        public void Deve_Rejeitar_Time_Nao_Principal_Com_Homonimos()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Principal = false, Homonimos = ["homonimo"] });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("Não é possível adicionar times homônimos a um time que não é principal");
        }

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(RequestValido());

            resultado.IsValid.ShouldBeTrue();
        }

        private static CriarTimeRequest RequestValido() => new(
            "Time Teste",
            "time-teste",
            "busca",
            [],
            false,
            true,
            true,
            [],
            null);
    }

    public class AtualizarTimeValidatorTest
    {
        private readonly AtualizarTimeValidator validator = new();

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(new AtualizarTimeRequest(
                "Time Teste",
                "time-teste",
                "busca",
                [],
                false,
                true,
                true,
                [],
                null));

            resultado.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(new AtualizarTimeRequest(
                "",
                "time-teste",
                "busca",
                [],
                false,
                true,
                true,
                [],
                null));

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do time é obrigatório");
        }
    }
}
