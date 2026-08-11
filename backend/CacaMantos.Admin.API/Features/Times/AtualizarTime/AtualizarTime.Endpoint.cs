using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Times;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Times.AtualizarTime
{
    internal sealed class AtualizarTimeEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.TimePorId, async (
                Guid id,
                AtualizarTimeRequest request,
                IValidator<AtualizarTimeRequest> validator,
                AtualizarTimeHandler handler,
                CancellationToken cancellationToken) =>
            {
                IResult? falha = await validator.ValidarAsync(request, cancellationToken);
                if (falha is not null)
                    return falha;
                return await handler.ExecutarAsync(id, request, cancellationToken);
            });
        }
    }
}
