using CacaMantos.Admin.API.Features.Lojas;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    internal sealed class CriarLojaValidator : AbstractValidator<CriarLojaRequest>
    {
        public CriarLojaValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nome).Nome();
            RuleFor(x => x.Identificador).Identificador();
            RuleForEach(x => x.Templates).SetValidator(new TemplateLojaValidator());
        }
    }
}
