using ExpedienT.Core.DTOs.Usuarios;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioService(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<IEnumerable<UsuarioDto>> ObtenerUsuariosAsync()
    {
        var usuarios = await _usuarioRepository.ObtenerUsuariosAsync();
        return usuarios.Select(MapearUsuario);
    }

    public async Task<UsuarioDto?> ObtenerUsuarioPorIdAsync(int idUsuario)
    {
        if (idUsuario <= 0)
            return null;

        var usuario = await _usuarioRepository.ObtenerUsuarioPorIdAsync(idUsuario);
        return usuario is null ? null : MapearUsuario(usuario);
    }

    public async Task<int> CrearUsuarioAsync(CrearUsuarioDto datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Nombre) ||
            string.IsNullOrWhiteSpace(datos.Correo) ||
            string.IsNullOrWhiteSpace(datos.Contrasena))
        {
            throw new ArgumentException("Nombre, correo y contraseña son obligatorios.");
        }

        if (datos.IdRol <= 0 || datos.IdInstitucion <= 0)
        {
            throw new ArgumentException("El rol y la institución deben ser válidos.");
        }

        var correo = datos.Correo.Trim().ToLowerInvariant();
        var usuarioExistente = await _usuarioRepository.ObtenerUsuarioPorCorreoAsync(correo);

        if (usuarioExistente is not null)
            throw new InvalidOperationException("Ya existe un usuario registrado con ese correo.");

        var usuario = new Usuario
        {
            Nombre = datos.Nombre.Trim(),
            Correo = correo,
            ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(datos.Contrasena),
            IdRol = datos.IdRol,
            IdInstitucion = datos.IdInstitucion,
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        return await _usuarioRepository.CrearUsuarioAsync(usuario);
    }

    public async Task<bool> ActualizarUsuarioAsync(
        int idUsuario,
        ActualizarUsuarioDto datos)
    {
        if (idUsuario <= 0)
            return false;

        var usuarioActual = await _usuarioRepository.ObtenerUsuarioPorIdAsync(idUsuario);
        if (usuarioActual is null)
            return false;

        var correo = datos.Correo.Trim().ToLowerInvariant();
        var usuarioConCorreo = await _usuarioRepository.ObtenerUsuarioPorCorreoAsync(correo);

        if (usuarioConCorreo is not null &&
            usuarioConCorreo.IdUsuario != idUsuario)
        {
            throw new InvalidOperationException("El correo ya está registrado por otro usuario.");
        }

        var usuario = new Usuario
        {
            IdUsuario = idUsuario,
            Nombre = datos.Nombre.Trim(),
            Correo = correo,
            ContrasenaHash = usuarioActual.ContrasenaHash,
            IdRol = datos.IdRol,
            IdInstitucion = datos.IdInstitucion,
            Estado = datos.Estado,
            FechaCreacion = usuarioActual.FechaCreacion
        };

        return await _usuarioRepository.ActualizarUsuarioAsync(usuario);
    }

    private static UsuarioDto MapearUsuario(Usuario usuario)
    {
        return new UsuarioDto
        {
            IdUsuario = usuario.IdUsuario,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            IdRol = usuario.IdRol,
            IdInstitucion = usuario.IdInstitucion,
            Estado = usuario.Estado,
            FechaCreacion = usuario.FechaCreacion
        };
    }
}
