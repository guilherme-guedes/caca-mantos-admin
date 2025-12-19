using CacaMantos.Admin.API.Application.DTO;
using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Times;

public class ObterTimeRequest
{
    public string Id { get; set; }
}

public class ObterTimeEndpoint : Endpoint<ObterTimeRequest, TimeResponse>
{
    private readonly TimeApplicationService _timeApplicationService;

    public ObterTimeEndpoint(TimeApplicationService timeApplicationService)
    {
        _timeApplicationService = timeApplicationService;
    }

    public override void Configure()
    {
        Get("/times/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(ObterTimeRequest req, CancellationToken ct)
    {
        var result = await _timeApplicationService.Obter(req.Id);
        await Send.OkAsync(result, ct);
    }
}

