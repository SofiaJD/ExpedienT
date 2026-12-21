using ExpedienT.Mobile.Models.Autenticacion;
using Microsoft.Maui.Storage;
using System.Net.Http.Json;
using System.Text.Json;

namespace ExpedienT.Mobile.Services.Autenticacion;

public class AuthService
{
    private readonly HttpClient _httpClient;

    private const string ClaveSesion = "expedient_sesion";
    private const string ClaveRecordar = "expedient_recordar";

    public LoginResponseDto? SesionActual { get; private set; }

    public string? TokenActual => SesionActual?.Token;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Iniciar sesión
    public async Task<LoginResponseDto> IniciarSesionAsync(
        string correo,
        string contrasena,
        bool recordarSesion = false)
    {
        var solicitud = new LoginRequestDto
        {
            Correo = correo.Trim(),
            Contrasena = contrasena
        };

        using var respuesta =
            await _httpClient.PostAsJsonAsync(
                "api/Auth/login",
                solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var contenido =
                await respuesta.Content.ReadAsStringAsync();

            var mensaje = ObtenerMensajeError(contenido);

            throw new HttpRequestException(mensaje);
        }

        var resultado =
            await respuesta.Content
                .ReadFromJsonAsync<LoginResponseDto>();

        if (resultado is null ||
            string.IsNullOrWhiteSpace(resultado.Token))
        {
            throw new HttpRequestException(
                "La API no devolvió una respuesta de autenticación válida.");
        }

        // Eliminar cualquier sesión guardada anteriormente.
        CerrarSesion();

        // Guardar la sesión únicamente si se marcó la casilla.
        if (recordarSesion)
        {
            try
            {
                var sesionJson =
                    JsonSerializer.Serialize(resultado);

                await SecureStorage.Default.SetAsync(
                    ClaveSesion,
                    sesionJson);

                Preferences.Default.Set(ClaveRecordar, true);
            }
            catch (Exception)
            {
                CerrarSesion();

                throw new HttpRequestException(
                    "No fue posible guardar la sesión. " +
                    "Intente nuevamente sin marcar Recordar sesión.");
            }
        }

        SesionActual = resultado;

        return resultado;
    }

    // Recuperar la sesión al abrir la aplicación.
    public async Task<bool> RestaurarSesionAsync()
    {
        try
        {
            bool recordar =
                Preferences.Default.Get(ClaveRecordar, false);

            if (!recordar)
                return false;

            var sesionJson =
                await SecureStorage.Default.GetAsync(ClaveSesion);

            if (string.IsNullOrWhiteSpace(sesionJson))
            {
                CerrarSesion();
                return false;
            }

            var sesion =
                JsonSerializer.Deserialize<LoginResponseDto>(
                    sesionJson);

            if (sesion is null ||
                string.IsNullOrWhiteSpace(sesion.Token) ||
                sesion.IdUsuario <= 0)
            {
                CerrarSesion();
                return false;
            }

            // Comprobar la fecha de expiración.
            if (sesion.FechaExpiracion.ToUniversalTime()
                <= DateTime.UtcNow)
            {
                CerrarSesion();
                return false;
            }

            SesionActual = sesion;

            return true;
        }
        catch (Exception)
        {
            CerrarSesion();
            return false;
        }
    }

    // Cerrar sesión y eliminar los datos almacenados.
    public void CerrarSesion()
    {
        SesionActual = null;

        Preferences.Default.Set(ClaveRecordar, false);

        try
        {
            SecureStorage.Default.Remove(ClaveSesion);
        }
        catch (Exception)
        {
            // La restauración permanece desactivada.
            System.Diagnostics.Debug.WriteLine(
                "No se pudo eliminar la sesión almacenada.");
        }
    }

    // Obtener mensajes de error de la API.
    private static string ObtenerMensajeError(string contenido)
    {
        try
        {
            using var documento =
                JsonDocument.Parse(contenido);

            if (documento.RootElement.TryGetProperty(
                "mensaje",
                out var mensaje))
            {
                return mensaje.GetString()
                    ?? "No fue posible iniciar sesión.";
            }
        }
        catch (JsonException)
        {
            // La respuesta no contiene JSON válido.
        }

        return "No fue posible iniciar sesión. " +
               "Verifique sus credenciales.";
    }
}