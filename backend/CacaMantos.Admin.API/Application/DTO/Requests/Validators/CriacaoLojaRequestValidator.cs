using CacaMantos.Admin.API.Application.DTO;
using FastEndpoints;
using FluentValidation;

namespace CacaMantos.Admin.API.Application.DTO.Requests.Validators;

public class CriacaoLojaRequestValidator : Validator<CriacaoLojaRequest>
{
    public CriacaoLojaRequestValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome da loja é obrigatório");

        RuleFor(x => x.Site)
            .NotEmpty().WithMessage("O site da loja é obrigatório")
            .Must(BeValidUrl).WithMessage("O site da loja é inválido");

        RuleFor(x => x.UrlBusca)
            .NotEmpty().WithMessage("A URL de busca da loja é obrigatória")
            .Must(BeValidUrl).WithMessage("A URL de busca da loja é inválida");

        RuleFor(x => x.Times)
            .NotEmpty().WithMessage("A loja precisa ter pelo menos um time");
    }

    private static bool BeValidUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
               && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }
}

