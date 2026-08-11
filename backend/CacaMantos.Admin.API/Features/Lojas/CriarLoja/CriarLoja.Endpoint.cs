using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Lojas;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Lojas.CriarLoja
{
    internal sealed class CriarLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Lojas, async (
                CriarLojaRequest request,
                IValidator<CriarLojaRequest> validator,
                CriarLojaHandler handler,
                CancellationToken cancellationToken) =>
            {
                IResult? falha = await validator.ValidarAsync(request, cancellationToken);
                if (falha is not null)
                    return falha;
                return await handler.ExecutarAsync(request, cancellationToken);
            });
        }
    }
}
