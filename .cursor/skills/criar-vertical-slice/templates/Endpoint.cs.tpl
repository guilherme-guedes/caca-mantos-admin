{{USINGS}}
namespace {{NAMESPACE}};

internal sealed class {{USE_CASE}}Endpoint : IApiEndpoint
{
    public void MapEndpoints(WebApplication app)
    {
        app.MapGet(RouteConsts.{{MODULO}}, async (
            [AsParameters] {{USE_CASE}}Request request,
            {{USE_CASE}}Handler handler,
            CancellationToken cancellationToken) =>
        {
            return Results.Ok(await handler.ExecutarAsync(request, cancellationToken));
        });
    }
}
