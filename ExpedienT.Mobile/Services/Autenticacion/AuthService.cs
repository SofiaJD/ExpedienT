using ExpedienT.Mobile.Models.Autenticacion;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ExpedienT.Mobile.Services.Autenticacion;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private const string KeySesionSegura = "expedient_sesion_jwt";

    public LoginResponseDto? SesionActual { get; private set; }

    public string? TokenActual => SesionActual?.Token;

    // Control de acceso por rol (Punto 1)
    public bool EstaAutenticado => SesionActual is not null && !string.IsNullOrWhiteSpace(SesionActual.Token) && SesionActual.FechaExpiracion > DateTime.UtcNow;
    public bool EsAdministrador => SesionActual?.IdRol == 1; // Ajusta el ID si Admin tiene otro número en tu BD

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponseDto> IniciarSesionAsync(string correo, string contrasena)
    {
        // Validaciones de seguridad antes de enviar a la API (Punto 3)
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
            throw new ArgumentException("Por favor, ingrese su correo y contraseña.");

        var correoLimpio = correo.Trim();
        if (!EsCorreoValido(correoLimpio))
            throw new ArgumentException("El formato del correo electrónico no es válido.");

        var solicitud = new LoginRequestDto
        {
            Correo = correoLimpio,
            Contrasena = contrasena
        };

        try
        {
            using var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/login", solicitud);

            if (!respuesta.IsSuccessStatusCode)
            {
                var contenido = await respuesta.Content.ReadAsStringAsync();
                var mensaje = ObtenerMensajeError(contenido);
                throw new HttpRequestException(mensaje);
            }

            var resultado = await respuesta.Content.ReadFromJsonAsync<LoginResponseDto>();

            if (resultado is null || string.IsNullOrWhiteSpace(resultado.Token))
                throw new HttpRequestException("La API no devolvió una respuesta de autenticación válida.");

            SesionActual = resultado;

            // Guardar sesión cifrada en el dispositivo (Punto 3)
            var jsonSesion = JsonSerializer.Serialize(resultado);
            await SecureStorage.Default.SetAsync(KeySesionSegura, jsonSesion);

            return resultado;
        }
        catch (HttpRequestException)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            throw new Exception("Tiempo de espera agotado. Verifique su conexión a internet.");
        }
        catch (Exception ex) when (ex is not ArgumentException)
        {
            throw new Exception("No se pudo conectar con el servidor. Intente más tarde.");
        }
    }

    // Restaura la sesión si el usuario cerró y volvió a abrir la app
    public async Task<bool> RestaurarSesionAsync()
    {
        try
        {
            var json = await SecureStorage.Default.GetAsync(KeySesionSegura);
            if (string.IsNullOrWhiteSpace(json)) return false;

            var sesionGuardada = JsonSerializer.Deserialize<LoginResponseDto>(json);
            if (sesionGuardada is null || sesionGuardada.FechaExpiracion <= DateTime.UtcNow)
            {
                CerrarSesion();
                return false;
            }

            SesionActual = sesionGuardada;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void CerrarSesion()
    {
        SesionActual = null;
        SecureStorage.Default.Remove(KeySesionSegura);
    }

    private static bool EsCorreoValido(string correo)
    {
        return Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
    }

    private static string ObtenerMensajeError(string contenido)
    {
        try
        {
            using var documento = JsonDocument.Parse(contenido);
            if (documento.RootElement.TryGetProperty("mensaje", out var mensaje))
            {
                return mensaje.GetString() ?? "No fue posible iniciar sesión.";
            }
        }
        catch (JsonException) { }

        return "No fue posible iniciar sesión. Verifique sus credenciales.";
    }
}
