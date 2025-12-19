using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Times;

public class DeletarTimeRequest
{
    public string Id { get; set; }
}

public class DeletarTimeEndpoint : Endpoint<DeletarTimeRequest>
{
    private readonly TimeApplicationService _timeApplicationService;

    public DeletarTimeEndpoint(TimeApplicationService timeApplicationService)
    {
        _timeApplicationService = timeApplicationService;
    }

    public override void Configure()
    {
        Delete("/times/{id}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeletarTimeRequest req, CancellationToken ct)
    {
        await _timeApplicationService.Excluir(req.Id);
        await Send.NoContentAsync(ct);
    }
}

