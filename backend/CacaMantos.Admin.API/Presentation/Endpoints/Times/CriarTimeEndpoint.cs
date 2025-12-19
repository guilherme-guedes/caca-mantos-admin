using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Times;

public class CriarTimeEndpoint : Endpoint<CriacaoTimeRequest, TimeResponse>
{
    private readonly TimeApplicationService _timeApplicationService;

    public CriarTimeEndpoint(TimeApplicationService timeApplicationService)
    {
        _timeApplicationService = timeApplicationService;
    }

    public override void Configure()
    {
        Post("/times");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CriacaoTimeRequest req, CancellationToken ct)
    {
        var result = await _timeApplicationService.Criar(req);
        await Send.OkAsync(result, ct);
    }
}

