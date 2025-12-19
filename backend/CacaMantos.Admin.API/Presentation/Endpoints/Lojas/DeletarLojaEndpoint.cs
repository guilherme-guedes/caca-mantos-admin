using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Lojas;

public class DeletarLojaRequest
{
    public string Id { get; set; }
}

public class DeletarLojaEndpoint : Endpoint<DeletarLojaRequest>
{
    private readonly LojaApplicationService _lojaApplicationService;

    public DeletarLojaEndpoint(LojaApplicationService lojaApplicationService)
    {
        _lojaApplicationService = lojaApplicationService;
    }

    public override void Configure()
    {
        Delete("/lojas/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeletarLojaRequest req, CancellationToken ct)
    {
        await _lojaApplicationService.Excluir(req.Id);
        await Send.NoContentAsync(ct);
    }
}

