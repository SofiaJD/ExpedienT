using ExpedienT.Mobile.Models.Usuarios;
using ExpedienT.Mobile.Services.Autenticacion;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Usuarios;

public class UsuarioService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public UsuarioService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    // Obtener autorización de la sesión actual
    private AuthenticationHeaderValue ObtenerAutorizacion()
    {
        var sesion = _authService.SesionActual;

        if (sesion is null ||
            string.IsNullOrWhiteSpace(sesion.Token))
        {
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");
        }

        return new AuthenticationHeaderValue(
            "Bearer",
            sesion.Token);
    }

    // Consultar todos los usuarios
    public async Task<List<UsuarioDto>> ObtenerUsuariosAsync()
    {
        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Usuarios");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);

        var usuarios =
            await respuesta.Content
                .ReadFromJsonAsync<List<UsuarioDto>>();

        return usuarios ?? new List<UsuarioDto>();
    }

    // Consultar un usuario por su identificador
    public async Task<UsuarioDto> ObtenerUsuarioPorIdAsync(
        int idUsuario)
    {
        if (idUsuario <= 0)
        {
            throw new ArgumentException(
                "El identificador del usuario no es válido.");
        }

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/Usuarios/{idUsuario}");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);

        var usuario =
            await respuesta.Content
                .ReadFromJsonAsync<UsuarioDto>();

        return usuario ??
            throw new InvalidOperationException(
                "No se pudo obtener el usuario.");
    }

    // Registrar un nuevo usuario
    public async Task CrearUsuarioAsync(
        string nombre,
        string correo,
        string contrasena,
        int idRol,
        int idInstitucion)
    {
        ValidarDatos(
            nombre,
            correo,
            idRol,
            idInstitucion);

        if (string.IsNullOrWhiteSpace(contrasena))
        {
            throw new ArgumentException(
                "La contraseña es obligatoria.");
        }

        if (contrasena.Length < 8 ||
            contrasena.Length > 100)
        {
            throw new ArgumentException(
                "La contraseña debe tener entre 8 y 100 caracteres.");
        }

        var datos = new
        {
            Nombre = nombre.Trim(),
            Correo = correo.Trim(),
            Contrasena = contrasena,
            IdRol = idRol,
            IdInstitucion = idInstitucion
        };

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Post,
            "api/Usuarios");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);
    }

    // Actualizar un usuario existente
    public async Task ActualizarUsuarioAsync(
        int idUsuario,
        string nombre,
        string correo,
        int idRol,
        int idInstitucion,
        bool estado)
    {
        if (idUsuario <= 0)
        {
            throw new ArgumentException(
                "El identificador del usuario no es válido.");
        }

        ValidarDatos(
            nombre,
            correo,
            idRol,
            idInstitucion);

        var datos = new
        {
            Nombre = nombre.Trim(),
            Correo = correo.Trim(),
            IdRol = idRol,
            IdInstitucion = idInstitucion,
            Estado = estado
        };

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Usuarios/{idUsuario}");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);
    }

    // Validar datos del formulario
    private static void ValidarDatos(
        string nombre,
        string correo,
        int idRol,
        int idInstitucion)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException(
                "El nombre del usuario es obligatorio.");
        }

        if (nombre.Trim().Length > 150)
        {
            throw new ArgumentException(
                "El nombre no puede superar los 150 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(correo))
        {
            throw new ArgumentException(
                "El correo electrónico es obligatorio.");
        }

        if (correo.Trim().Length > 150)
        {
            throw new ArgumentException(
                "El correo no puede superar los 150 caracteres.");
        }

        if (!new EmailAddressAttribute().IsValid(correo.Trim()))
        {
            throw new ArgumentException(
                "Ingrese un correo electrónico válido.");
        }

        if (idRol <= 0)
        {
            throw new ArgumentException(
                "Debe seleccionar un rol.");
        }

        if (idInstitucion <= 0)
        {
            throw new ArgumentException(
                "Debe seleccionar una institución.");
        }
    }

    // Validar respuestas de la API
    private static void ValidarRespuesta(
        HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode)
            return;

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }

        string mensaje = respuesta.StatusCode switch
        {
            HttpStatusCode.BadRequest =>
                "Los datos enviados no son válidos.",

            HttpStatusCode.Forbidden =>
                "No tienes permisos para realizar esta operación.",

            HttpStatusCode.NotFound =>
                "El usuario solicitado no existe.",

            HttpStatusCode.Conflict =>
                "Existe un conflicto con los datos del usuario.",

            HttpStatusCode.InternalServerError =>
                "Se produjo un error interno en el servidor.",

            _ =>
                "No fue posible completar la operación."
        };

        throw new HttpRequestException(
            mensaje,
            null,
            respuesta.StatusCode);
    }
}