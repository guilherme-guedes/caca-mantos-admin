using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Lojas;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Lojas.AtualizarLoja
{
    internal sealed class AtualizarLojaEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.LojaPorId, async (
                Guid id,
                AtualizarLojaRequest request,
                IValidator<AtualizarLojaRequest> validator,
                AtualizarLojaHandler handler,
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
