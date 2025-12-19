using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Times;

public class AtualizarTimeEndpoint : Endpoint<EdicaoTimeRequest, TimeResponse>
{
    private readonly TimeApplicationService _timeApplicationService;

    public AtualizarTimeEndpoint(TimeApplicationService timeApplicationService)
    {
        _timeApplicationService = timeApplicationService;
    }

    public override void Configure()
    {
        Put("/times/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(EdicaoTimeRequest req, CancellationToken ct)
    {
        var result = await _timeApplicationService.Atualizar(req);
        await Send.OkAsync(result, ct);
    }
}

