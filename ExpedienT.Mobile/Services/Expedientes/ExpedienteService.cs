using ExpedienT.Mobile.Models.Expedientes;
using ExpedienT.Mobile.Services.Autenticacion;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Expedientes;

public class ExpedienteService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public ExpedienteService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<ExpedienteDto>> ObtenerExpedientesAsync()
    {
        var sesion = _authService.SesionActual;

        if (sesion is null || string.IsNullOrWhiteSpace(sesion.Token))
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");

        if (sesion.IdInstitucion <= 0)
            throw new InvalidOperationException(
                "No se encontró una institución asociada al usuario.");

        var endpoint =
            $"api/Expedientes/institucion/{sesion.IdInstitucion}";

        using var solicitud =
            new HttpRequestMessage(HttpMethod.Get, endpoint);

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", sesion.Token);

        using var respuesta = await _httpClient.SendAsync(solicitud);

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            throw new UnauthorizedAccessException(
                "La API rechazó el token de autenticación.");

        respuesta.EnsureSuccessStatusCode();

        var expedientes =
            await respuesta.Content.ReadFromJsonAsync<List<ExpedienteDto>>();

        return expedientes ?? new List<ExpedienteDto>();
    }

    public async Task<int> RegistrarExpedienteAsync(
        CrearExpedienteDto expediente)
    {
        var sesion = _authService.SesionActual;

        if (sesion is null || string.IsNullOrWhiteSpace(sesion.Token))
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");

        if (sesion.IdInstitucion <= 0)
            throw new InvalidOperationException(
                "No se encontró una institución asociada al usuario.");

        expediente.IdInstitucion = sesion.IdInstitucion;

        using var solicitud =
            new HttpRequestMessage(
                HttpMethod.Post,
                "api/Expedientes");

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", sesion.Token);

        solicitud.Content = JsonContent.Create(expediente);

        using var respuesta = await _httpClient.SendAsync(solicitud);

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            throw new UnauthorizedAccessException(
                "La sesión ha expirado o la API rechazó la autenticación.");

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(detalle)
                    ? "No fue posible registrar el expediente."
                    : detalle);
        }

        var resultado =
            await respuesta.Content.ReadFromJsonAsync<RespuestaRegistroExpediente>();

        if (resultado is null || resultado.IdExpediente <= 0)
            throw new HttpRequestException(
                "La API no devolvió un identificador válido del expediente.");

        return resultado.IdExpediente;
    }

    private class RespuestaRegistroExpediente
    {
        public int IdExpediente { get; set; }
    }
}
