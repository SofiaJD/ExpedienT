using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class NotificacionRepository : INotificacionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public NotificacionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Notificacion>> ObtenerNotificacionesPorUsuarioAsync(int idUsuario)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Notificacion>(
            "dbo.sp_ObtenerNotificacionesPorUsuario",
            new { IdUsuario = idUsuario },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> CrearNotificacionAsync(Notificacion notificacion)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearNotificacion",
            new
            {
                notificacion.IdUsuario,
                notificacion.Mensaje
            },
            commandType: CommandType.StoredProcedure
        );
    }


    public async Task<bool> MarcarNotificacionComoLeidaAsync(int idNotificacion, int idUsuario)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_MarcarNotificacionComoLeida",
            new
            {
                IdNotificacion = idNotificacion,
                IdUsuario = idUsuario
            },
            commandType: CommandType.StoredProcedure
        );
    }

}
