using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Dashboard;

public class ObterQuantidadeTimesEndpoint : EndpointWithoutRequest<int>
{
    private readonly DashboardApplicationService _dashboardService;

    public ObterQuantidadeTimesEndpoint(DashboardApplicationService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public override void Configure()
    {
        Get("/dashboard/quantidade-times");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await _dashboardService.ObterQuantidadeTimes();
        await Send.OkAsync(result, ct);
    }
}

