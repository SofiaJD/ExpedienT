using Dapper;
using ExpedienT.Core.DTOs.Dashboard;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DashboardRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DashboardDto> ObtenerDashboardAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        using var resultados = await connection.QueryMultipleAsync(
            "dbo.sp_ObtenerDashboard",
            commandType: CommandType.StoredProcedure
        );

        var dashboard = await resultados.ReadSingleAsync<DashboardDto>();

        var actividades = await resultados.ReadAsync<ActividadRecienteDto>();

        dashboard.ActividadesRecientes = actividades;

        return dashboard;
    }
}
