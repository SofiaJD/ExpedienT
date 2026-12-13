using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class InstitucionRepository : IInstitucionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public InstitucionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Institucion>> ObtenerInstitucionesAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Institucion>(
            "dbo.sp_ObtenerInstituciones",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<Institucion?> ObtenerInstitucionPorIdAsync(
        int idInstitucion)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Institucion>(
            "dbo.sp_ObtenerInstitucionPorId",
            new { IdInstitucion = idInstitucion },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> CrearInstitucionAsync(Institucion institucion)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearInstitucion",
            new
            {
                institucion.Nombre,
                institucion.TipoInstitucion,
                institucion.Direccion
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> ActualizarInstitucionAsync(
        Institucion institucion)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_ActualizarInstitucion",
            new
            {
                institucion.IdInstitucion,
                institucion.Nombre,
                institucion.TipoInstitucion,
                institucion.Direccion,
                institucion.Estado
            },
            commandType: CommandType.StoredProcedure
        );
    }
}
