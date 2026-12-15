using ExpedienT.Mobile.Models.Autenticacion;
using System.Net.Http.Json;
using System.Text.Json;

namespace ExpedienT.Mobile.Services.Autenticacion;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public LoginResponseDto? SesionActual { get; private set; }

    public string? TokenActual => SesionActual?.Token;

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponseDto> IniciarSesionAsync(string correo, string contrasena)
    {
        var solicitud = new LoginRequestDto
        {
            Correo = correo.Trim(),
            Contrasena = contrasena
        };

        using var respuesta = await _httpClient.PostAsJsonAsync("api/Auth/login", solicitud);

        if (!respuesta.IsSuccessStatusCode)
        {
            var contenido = await respuesta.Content.ReadAsStringAsync();
            var mensaje = ObtenerMensajeError(contenido);

            throw new HttpRequestException(mensaje);
        }

        var resultado = await respuesta.Content.ReadFromJsonAsync<LoginResponseDto>();

        if (resultado is null || string.IsNullOrWhiteSpace(resultado.Token))
        {
            throw new HttpRequestException("La API no devolvió una respuesta de autenticación válida.");
        }

        // Se conserva únicamente en memoria durante la ejecución.
        SesionActual = resultado;

        return resultado;
    }

    public void CerrarSesion()
    {
        SesionActual = null;
    }

    private static string ObtenerMensajeError(string contenido)
    {
        try
        {
            using var documento = JsonDocument.Parse(contenido);

            if (documento.RootElement.TryGetProperty("mensaje", out var mensaje))
            {
                return mensaje.GetString()
                    ?? "No fue posible iniciar sesión.";
            }
        }
        catch (JsonException)
        {
            // La respuesta no contiene JSON válido.
        }

        return "No fue posible iniciar sesión. Verifique sus credenciales.";
    }
}
