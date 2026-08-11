using CacaMantos.Admin.API.Features.Templates.AtualizarTemplate;
using CacaMantos.Admin.API.Features.Templates.CriarTemplate;
using FluentValidation.Results;
using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Features.Templates
{
    public class CriarTemplateValidatorTest
    {
        private readonly CriarTemplateValidator validator = new();

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do template é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Maior_Que_50()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = new string('a', 51) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do template deve ter no máximo 50 caracteres");
        }

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(RequestValido());

            resultado.IsValid.ShouldBeTrue();
        }

        private static CriarTemplateRequest RequestValido() => new(
            "Template Teste",
            [],
            [],
            [],
            [],
            [],
            [],
            [],
            [],
            []);
    }

    public class AtualizarTemplateValidatorTest
    {
        private readonly AtualizarTemplateValidator validator = new();

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(new AtualizarTemplateRequest(
                "Template Teste",
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                []));

            resultado.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(new AtualizarTemplateRequest(
                "",
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                [],
                []));

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome do template é obrigatório");
        }
    }
}
