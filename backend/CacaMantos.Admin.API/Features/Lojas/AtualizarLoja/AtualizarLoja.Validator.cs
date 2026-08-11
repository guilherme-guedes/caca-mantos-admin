using CacaMantos.Admin.API.Features.Lojas;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    internal sealed class AtualizarLojaValidator : AbstractValidator<AtualizarLojaRequest>
    {
        public AtualizarLojaValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nome).Nome();
            RuleFor(x => x.Identificador).Identificador();
            RuleForEach(x => x.Templates).SetValidator(new TemplateLojaValidator());
        }
    }
}
