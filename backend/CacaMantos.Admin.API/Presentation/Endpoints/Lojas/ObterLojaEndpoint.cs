using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Lojas;

public class ObterLojaRequest
{
    public string Id { get; set; }
}

public class ObterLojaEndpoint : Endpoint<ObterLojaRequest, LojaResponse>
{
    private readonly LojaApplicationService _lojaApplicationService;

    public ObterLojaEndpoint(LojaApplicationService lojaApplicationService)
    {
        _lojaApplicationService = lojaApplicationService;
    }

    public override void Configure()
    {
        Get("/lojas/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ObterLojaRequest req, CancellationToken ct)
    {
        var result = await _lojaApplicationService.Obter(Guid.Parse(req.Id));
        await Send.OkAsync(result, ct);
    }
}

