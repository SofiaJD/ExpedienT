using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IUsuarioRepository
{
    Task<IEnumerable<Usuario>> ObtenerUsuariosAsync();

    Task<Usuario?> ObtenerUsuarioPorIdAsync(int idUsuario);

    Task<Usuario?> ObtenerUsuarioPorCorreoAsync(string correo);

    Task<int> CrearUsuarioAsync(Usuario usuario);

    Task<bool> ActualizarUsuarioAsync(Usuario usuario);

    // Actualizar la contraseña del usuario
    Task<bool> ActualizarContrasenaAsync(
        int idUsuario,
        string nuevaContrasenaHash);
}