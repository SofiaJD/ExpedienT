using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class UsuarioAutenticacionRepository
    : IUsuarioAutenticacionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UsuarioAutenticacionRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Usuario>(
            "dbo.sp_ObtenerUsuarioPorCorreo",
            new { Correo = correo },
            commandType: CommandType.StoredProcedure
        );
    }
}