using CacaMantos.Admin.API.Common.Utils;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Lojas
{
    internal static class LojaValidacoes
    {
        public static IRuleBuilderOptions<T, string> Nome<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O nome da loja é obrigatório")
                .MaximumLength(50).WithMessage("O nome da loja deve ter no máximo 50 caracteres");

        public static IRuleBuilderOptions<T, string> Identificador<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O identificador da loja é obrigatório")
                .MaximumLength(50).WithMessage("O identificador da loja deve ter no máximo 50 caracteres");
    }

    internal sealed class TemplateLojaValidator : AbstractValidator<TemplateLojaRequest>
    {
        public TemplateLojaValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.IdTemplate)
                .NotEmpty().WithMessage("O template é obrigatório");

            RuleFor(x => x.Site)
                .NotEmpty().WithMessage("O site da loja é obrigatório")
                .MaximumLength(60).WithMessage("O site da loja deve ter no máximo 60 caracteres")
                .Must(UrlUtils.UrlValida).WithMessage("O site da loja é inválido");

            RuleFor(x => x.UrlBuscaTime)
                .NotEmpty().WithMessage("A URL de busca da loja é obrigatória")
                .MaximumLength(130).WithMessage("A URL de busca da loja deve ter no máximo 130 caracteres")
                .Must(UrlUtils.UrlValida).WithMessage("A URL de busca da loja é inválida");
        }
    }
}
