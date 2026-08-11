using CacaMantos.Admin.API.Common.Endpoints;
using CacaMantos.Admin.API.Common.Validation;
using CacaMantos.Admin.API.Features.Templates;
using FluentValidation;

namespace CacaMantos.Admin.API.Features.Templates.CriarTemplate
{
    internal sealed class CriarTemplateEndpoint : IApiEndpoint
    {
        public void MapEndpoints(WebApplication app)
        {
            app.MapPost(RouteConsts.Templates, async (
                CriarTemplateRequest request,
                IValidator<CriarTemplateRequest> validator,
                CriarTemplateHandler handler,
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
