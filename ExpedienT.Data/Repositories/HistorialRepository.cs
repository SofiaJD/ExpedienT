using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class HistorialRepository : IHistorialRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public HistorialRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Historial>> ObtenerHistorialPorExpedienteAsync(int idExpediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Historial>(
            "dbo.sp_ObtenerHistorialPorExpediente",
            new { IdExpediente = idExpediente },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> RegistrarHistorialAsync(Historial historial)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_RegistrarHistorial",
            new
            {
                historial.IdUsuario,
                historial.IdExpediente,
                historial.Accion,
                historial.Detalle
            },
            commandType: CommandType.StoredProcedure
        );
    }
}
