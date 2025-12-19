using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Lojas;

public class AtualizarLojaEndpoint : Endpoint<EdicaoLojaRequest, LojaResponse>
{
    private readonly LojaApplicationService _lojaApplicationService;

    public AtualizarLojaEndpoint(LojaApplicationService lojaApplicationService)
    {
        _lojaApplicationService = lojaApplicationService;
    }

    public override void Configure()
    {
        Put("/lojas/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(EdicaoLojaRequest req, CancellationToken ct)
    {
        var result = await _lojaApplicationService.Atualizar(req);
        await Send.OkAsync(result, ct);
    }
}

