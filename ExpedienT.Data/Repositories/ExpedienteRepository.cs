
using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class ExpedienteRepository : IExpedienteRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ExpedienteRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Expediente>> ObtenerExpedientesAsync(
        int idInstitucion)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Expediente>(
            "dbo.sp_ObtenerExpedientesPorInstitucion",
            new { IdInstitucion = idInstitucion },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Expediente?> ObtenerExpedientePorIdAsync(
        int idExpediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Expediente>(
            "dbo.sp_ObtenerExpedientePorId",
            new { IdExpediente = idExpediente },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CrearExpedienteAsync(Expediente expediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearExpediente",
            new
            {
                expediente.Codigo,
                expediente.Nombre,
                expediente.Identificacion,
                expediente.Correo,
                expediente.Telefono,
                expediente.Departamento,
                expediente.Cargo,
                expediente.FechaIngreso,
                expediente.IdInstitucion,
                expediente.IdUsuario
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ActualizarExpedienteAsync(
        Expediente expediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_ActualizarExpediente",
            new
            {
                expediente.IdExpediente,
                expediente.Codigo,
                expediente.Nombre,
                expediente.Identificacion,
                expediente.Correo,
                expediente.Telefono,
                expediente.Departamento,
                expediente.Cargo,
                expediente.FechaIngreso
            },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> EliminarExpedienteAsync(int idExpediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_EliminarExpediente",
            new { IdExpediente = idExpediente },
            commandType: CommandType.StoredProcedure);
    }
}
