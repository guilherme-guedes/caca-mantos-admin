using CacaMantos.Admin.API.Features.Templates;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    internal sealed class AtualizarTemplateValidator : AbstractValidator<AtualizarTemplateRequest>
    {
        public AtualizarTemplateValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nome).Nome();
        }
    }
}
