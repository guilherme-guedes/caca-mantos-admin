using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Lojas;

public class CriarLojaEndpoint : Endpoint<CriacaoLojaRequest, LojaResponse>
{
    private readonly LojaApplicationService _lojaApplicationService;

    public CriarLojaEndpoint(LojaApplicationService lojaApplicationService)
    {
        _lojaApplicationService = lojaApplicationService;
    }

    public override void Configure()
    {
        Post("/lojas");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CriacaoLojaRequest req, CancellationToken ct)
    {
        var result = await _lojaApplicationService.Criar(req);
        await Send.OkAsync(result, ct);
    }
}

