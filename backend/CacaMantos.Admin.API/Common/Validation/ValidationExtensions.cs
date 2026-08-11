using CacaMantos.Admin.API.Common.DTO;
using FluentValidation;
using FluentValidation.Results;

namespace CacaMantos.Admin.API.Common.Validation
{
    public static class ValidationExtensions
    {
        public static async Task<IResult?> ValidarAsync<T>(this IValidator<T> validator, T instancia, CancellationToken cancellationToken = default)
        {
            ValidationResult resultado = await validator.ValidateAsync(instancia, cancellationToken).ConfigureAwait(false);
            if (resultado.IsValid)
                return null;

            return Results.BadRequest(new ErrorResponseDTO(StatusCodes.Status400BadRequest, resultado.Errors[0].ErrorMessage));
        }
    }
}
