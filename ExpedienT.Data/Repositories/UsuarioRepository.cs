using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UsuarioRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // Obtener todos los usuarios
    public async Task<IEnumerable<Usuario>> ObtenerUsuariosAsync()
    {
        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Usuario>(
            "dbo.sp_ObtenerUsuarios",
            commandType: CommandType.StoredProcedure
        );
    }

    // Obtener usuario por identificador
    public async Task<Usuario?> ObtenerUsuarioPorIdAsync(
        int idUsuario)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Usuario>(
            "dbo.sp_ObtenerUsuarioPorId",
            new { IdUsuario = idUsuario },
            commandType: CommandType.StoredProcedure
        );
    }

    // Obtener usuario por correo electrónico
    public async Task<Usuario?> ObtenerUsuarioPorCorreoAsync(
        string correo)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Usuario>(
            "dbo.sp_ObtenerUsuarioPorCorreo",
            new { Correo = correo.Trim() },
            commandType: CommandType.StoredProcedure
        );
    }

    // Crear un nuevo usuario
    public async Task<int> CrearUsuarioAsync(
        Usuario usuario)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearUsuario",
            new
            {
                usuario.Nombre,
                usuario.Correo,
                usuario.ContrasenaHash,
                usuario.IdRol,
                usuario.IdInstitucion
            },
            commandType: CommandType.StoredProcedure
        );
    }

    // Actualizar información del usuario
    public async Task<bool> ActualizarUsuarioAsync(
        Usuario usuario)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_ActualizarUsuario",
            new
            {
                usuario.IdUsuario,
                usuario.Nombre,
                usuario.Correo,
                usuario.IdRol,
                usuario.IdInstitucion,
                usuario.Estado
            },
            commandType: CommandType.StoredProcedure
        );
    }

    // Actualizar contraseña del usuario
    public async Task<bool> ActualizarContrasenaAsync(
        int idUsuario,
        string nuevaContrasenaHash)
    {
        if (idUsuario <= 0 ||
            string.IsNullOrWhiteSpace(nuevaContrasenaHash))
        {
            return false;
        }

        using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            UPDATE dbo.Usuarios
            SET ContrasenaHash = @ContrasenaHash
            WHERE IdUsuario = @IdUsuario
              AND Estado = 1;

            SELECT CONVERT(BIT,
                CASE
                    WHEN @@ROWCOUNT = 1 THEN 1
                    ELSE 0
                END);
        ";

        return await connection.QuerySingleAsync<bool>(
            sql,
            new
            {
                IdUsuario = idUsuario,
                ContrasenaHash = nuevaContrasenaHash
            },
            commandType: CommandType.Text
        );
    }
}