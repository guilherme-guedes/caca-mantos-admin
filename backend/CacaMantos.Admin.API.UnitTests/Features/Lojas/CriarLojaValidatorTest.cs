using CacaMantos.Admin.API.Features.Lojas;
using CacaMantos.Admin.API.Features.Lojas.AtualizarLoja;
using CacaMantos.Admin.API.Features.Lojas.CriarLoja;
using FluentValidation.Results;
using Shouldly;

namespace CacaMantos.Admin.API.UnitTests.Features.Lojas
{
    public class CriarLojaValidatorTest
    {
        private readonly CriarLojaValidator validator = new();

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome da loja é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Maior_Que_50()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Nome = new string('a', 51) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome da loja deve ter no máximo 50 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Identificador_Vazio()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Identificador = "" });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O identificador da loja é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Identificador_Maior_Que_50()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with { Identificador = new string('a', 51) });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O identificador da loja deve ter no máximo 50 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Template_Sem_IdTemplate()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { IdTemplate = "" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O template é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Template_Sem_Site()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { Site = "" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O site da loja é obrigatório");
        }

        [Fact]
        public void Deve_Rejeitar_Template_Site_Maior_Que_60()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { Site = $"https://{new string('a', 60)}.com" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O site da loja deve ter no máximo 60 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Template_Site_Invalido()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { Site = "site-invalido" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O site da loja é inválido");
        }

        [Fact]
        public void Deve_Rejeitar_Template_Sem_UrlBuscaTime()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { UrlBuscaTime = "" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("A URL de busca da loja é obrigatória");
        }

        [Fact]
        public void Deve_Rejeitar_Template_UrlBuscaTime_Maior_Que_130()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { UrlBuscaTime = $"https://exemplo.com/{new string('a', 120)}" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("A URL de busca da loja deve ter no máximo 130 caracteres");
        }

        [Fact]
        public void Deve_Rejeitar_Template_UrlBuscaTime_Invalida()
        {
            ValidationResult resultado = validator.Validate(RequestValido() with
            {
                Templates = [TemplateValido() with { UrlBuscaTime = "url-invalida" }]
            });

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("A URL de busca da loja é inválida");
        }

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(RequestValido());

            resultado.IsValid.ShouldBeTrue();
        }

        private static CriarLojaRequest RequestValido() => new(
            "Loja Teste",
            "loja-teste",
            false,
            true,
            [],
            [TemplateValido()]);

        private static TemplateLojaRequest TemplateValido() => new(
            null,
            Guid.NewGuid().ToString(),
            "https://exemplo.com",
            "https://exemplo.com/busca",
            true,
            1);
    }

    public class AtualizarLojaValidatorTest
    {
        private readonly AtualizarLojaValidator validator = new();

        [Fact]
        public void Deve_Validar_Request_Valido()
        {
            ValidationResult resultado = validator.Validate(new AtualizarLojaRequest(
                "Loja Teste",
                "loja-teste",
                false,
                true,
                [],
                [new TemplateLojaRequest(null, Guid.NewGuid().ToString(), "https://exemplo.com", "https://exemplo.com/busca", true, 1)]));

            resultado.IsValid.ShouldBeTrue();
        }

        [Fact]
        public void Deve_Rejeitar_Nome_Vazio()
        {
            ValidationResult resultado = validator.Validate(new AtualizarLojaRequest(
                "",
                "loja-teste",
                false,
                true,
                [],
                []));

            resultado.IsValid.ShouldBeFalse();
            resultado.Errors[0].ErrorMessage.ShouldBe("O nome da loja é obrigatório");
        }
    }
}
