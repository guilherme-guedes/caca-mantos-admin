using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using CacaMantos.Admin.API.Common.DTO;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Times;

public class ConsultarTimesEndpoint : Endpoint<PesquisaPaginadaTimeRequest, PaginaDTO<TimeResponse>>
{
    private readonly TimeApplicationService _timeApplicationService;

    public ConsultarTimesEndpoint(TimeApplicationService timeApplicationService)
    {
        _timeApplicationService = timeApplicationService;
    }

    public override void Configure()
    {
        Get("/times");
        AllowAnonymous();
    }

    public override async Task HandleAsync(PesquisaPaginadaTimeRequest req, CancellationToken ct)
    {
        var result = await _timeApplicationService.Consultar(req);
        await Send.OkAsync(result, ct);
    }
}

