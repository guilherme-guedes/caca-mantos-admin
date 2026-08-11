using FluentValidation;

namespace CacaMantos.Admin.API.Features.Templates
{
    internal static class TemplateValidacoes
    {
        public static IRuleBuilderOptions<T, string> Nome<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O nome do template é obrigatório")
                .MaximumLength(50).WithMessage("O nome do template deve ter no máximo 50 caracteres");
    }
}
