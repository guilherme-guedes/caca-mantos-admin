using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Times;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Times.CriarTime
{
    internal sealed class CriarTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Times, async (
                CriarTimeRequest request,
                IValidator<CriarTimeRequest> validator,
                CriarTimeHandler handler,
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
