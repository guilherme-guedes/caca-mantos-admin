using CacaMantos.Admin.API.Common.Utils;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Times
{
    internal static class TimeValidacoes
    {
        public static IRuleBuilderOptions<T, string> Nome<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O nome do time é obrigatório")
                .MaximumLength(50).WithMessage("O nome do time deve ter no máximo 50 caracteres");

        public static IRuleBuilderOptions<T, string> Identificador<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O identificador do time é obrigatório")
                .MaximumLength(40).WithMessage("O identificador do time deve ter no máximo 40 caracteres");

        public static IRuleBuilderOptions<T, string> NomeBusca<T>(this IRuleBuilder<T, string> rule)
            => rule.NotEmpty().WithMessage("O nome de busca do time é obrigatório")
                .MaximumLength(40).WithMessage("O nome de busca do time deve ter no máximo 40 caracteres");

        public static bool TimePrincipalValido(bool principal, string? timePrincipal)
            => !(principal && !string.IsNullOrWhiteSpace(timePrincipal));

        public static bool HomonimosValidos(bool principal, IList<string>? homonimos)
            => !(!principal && CollectionsUtils.IsNotNullOrEmpty(homonimos));
    }
}
