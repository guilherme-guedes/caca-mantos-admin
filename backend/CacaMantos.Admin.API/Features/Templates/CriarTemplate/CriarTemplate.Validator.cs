using CacaMantos.Admin.API.Features.Templates;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Templates.CriarTemplate
{
    internal sealed class CriarTemplateValidator : AbstractValidator<CriarTemplateRequest>
    {
        public CriarTemplateValidator()
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Nome).Nome();
        }
    }
}
