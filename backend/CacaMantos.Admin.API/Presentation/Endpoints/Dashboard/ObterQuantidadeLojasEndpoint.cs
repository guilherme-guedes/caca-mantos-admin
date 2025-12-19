using CacaMantos.Admin.API.Application.Services;
using FastEndpoints;

namespace CacaMantos.Admin.API.Presentation.Endpoints.Dashboard;

public class ObterQuantidadeLojasEndpoint : EndpointWithoutRequest<int>
{
    private readonly DashboardApplicationService _dashboardService;

    public ObterQuantidadeLojasEndpoint(DashboardApplicationService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public override void Configure()
    {
        Get("/dashboard/quantidade-lojas");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var result = await _dashboardService.ObterQuantidadeLojas();
        await Send.OkAsync(result, ct);
    }
}

