using ExpedienT.Core.DTOs.Dashboard;

namespace ExpedienT.Core.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardDto> ObtenerDashboardAsync();
}
