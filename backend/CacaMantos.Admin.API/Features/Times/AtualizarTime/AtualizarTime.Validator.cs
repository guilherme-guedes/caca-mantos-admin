using CacaMantos.Admin.API.Features.Times;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    internal sealed class AtualizarTimeValidator : AbstractValidator<AtualizarTimeRequest>
    {
        public AtualizarTimeValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nome).Nome();
            RuleFor(x => x.Identificador).Identificador();
            RuleFor(x => x.NomeBusca).NomeBusca();

            RuleFor(x => x)
                .Must(x => TimeValidacoes.TimePrincipalValido(x.Principal, x.TimePrincipal))
                .WithMessage("Não é possível definir um time principal para um time que é principal");

            RuleFor(x => x)
                .Must(x => TimeValidacoes.HomonimosValidos(x.Principal, x.Homonimos))
                .WithMessage("Não é possível adicionar times homônimos a um time que não é principal");
        }
    }
}
