using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Templates;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Templates.AtualizarTemplate
{
    internal sealed class AtualizarTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPut(RouteConsts.TemplatePorId, async (
                Guid id,
                AtualizarTemplateRequest request,
                IValidator<AtualizarTemplateRequest> validator,
                AtualizarTemplateHandler handler,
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
