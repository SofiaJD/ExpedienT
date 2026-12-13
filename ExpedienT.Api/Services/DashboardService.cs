using ExpedienT.Core.DTOs.Dashboard;
using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class DashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<DashboardDto> ObtenerDashboardAsync()
    {
        return await _dashboardRepository.ObtenerDashboardAsync();
    }
}
