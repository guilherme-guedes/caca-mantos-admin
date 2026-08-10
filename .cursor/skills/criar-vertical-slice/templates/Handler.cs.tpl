{{USINGS}}
namespace {{NAMESPACE}};

internal sealed class {{USE_CASE}}Handler(ContextoBanco db)
{
    public Task<IResult> ExecutarAsync({{USE_CASE}}Request request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
