using CacaMantos.Admin.API.Application.DTO;
using FastEndpoints;
using FluentValidation;

namespace CacaMantos.Admin.API.Application.DTO.Requests.Validators;

public class EdicaoTimeRequestValidator : Validator<EdicaoTimeRequest>
{
    public EdicaoTimeRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("O id do time é obrigatório")
            .Must(BeValidGuid).WithMessage("O id do time é inválido");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome do time é obrigatório");

        RuleFor(x => x.Identificador)
            .NotEmpty().WithMessage("O identificador do time é obrigatório");

        RuleFor(x => x.NomeBusca)
            .NotEmpty().WithMessage("O nome de busca do time é obrigatório");

        RuleFor(x => x.TimePrincipal)
            .Must((req, timePrincipal) => ValidarTimePrincipal(req.Principal, timePrincipal))
            .WithMessage("Não é possível definir um time principal para um time que é principal");

        RuleFor(x => x.Homonimos)
            .Must((req, homonimos) => ValidarHomonimos(req.Principal, homonimos))
            .WithMessage("Não é possível adicionar times homônimos a um time que não é principal");
    }

    private static bool BeValidGuid(string id)
    {
        return Guid.TryParse(id, out _);
    }

    private static bool ValidarTimePrincipal(bool principal, string timePrincipal)
    {
        if (principal && !string.IsNullOrEmpty(timePrincipal))
            return false;
        return true;
    }

    private static bool ValidarHomonimos(bool principal, IList<string> homonimos)
    {
        if (!principal && homonimos != null && homonimos.Count > 0)
            return false;
        return true;
    }
}

