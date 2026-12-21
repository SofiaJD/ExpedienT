using ExpedienT.Mobile.Models.Instituciones;
using ExpedienT.Mobile.Services.Autenticacion;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Instituciones;

public class InstitucionService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public InstitucionService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    // Consultar las instituciones registradas
    public async Task<List<InstitucionDto>>
        ObtenerInstitucionesAsync()
    {
        var sesion = _authService.SesionActual;

        if (sesion is null ||
            string.IsNullOrWhiteSpace(sesion.Token))
        {
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");
        }

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Instituciones");

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                sesion.Token);

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        if (respuesta.StatusCode ==
            HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "La sesión ha expirado.");
        }

        if (respuesta.StatusCode ==
            HttpStatusCode.Forbidden)
        {
            throw new HttpRequestException(
                "No tienes permisos para consultar las instituciones.",
                null,
                respuesta.StatusCode);
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                "No fue posible consultar las instituciones.",
                null,
                respuesta.StatusCode);
        }

        var instituciones =
            await respuesta.Content
                .ReadFromJsonAsync<List<InstitucionDto>>();

        return instituciones?
            .OrderBy(i => i.Nombre)
            .ToList()
            ?? new List<InstitucionDto>();
    }
}