using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using CacaMantos.Admin.API.Common.DTO;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Lojas;

public class ConsultarLojasEndpoint : Endpoint<PesquisaPaginadaLojaRequest, PaginaDTO<LojaResponse>>
{
    private readonly LojaApplicationService _lojaApplicationService;

    public ConsultarLojasEndpoint(LojaApplicationService lojaApplicationService)
    {
        _lojaApplicationService = lojaApplicationService;
    }

    public override void Configure()
    {
        Get("/lojas");
        AllowAnonymous();
    }

    public override async Task HandleAsync(PesquisaPaginadaLojaRequest req, CancellationToken ct)
    {
        var result = await _lojaApplicationService.Consultar(req);
        await Send.OkAsync(result, ct);
    }
}

