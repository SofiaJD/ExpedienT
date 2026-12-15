
using ExpedienT.Mobile.Models.Dashboard;
using ExpedienT.Mobile.Services.Autenticacion;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Dashboard;

public class DashboardService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public DashboardService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<DashboardDto> ObtenerDashboardAsync()
    {
        var token = _authService.TokenActual;

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new UnauthorizedAccessException(
                "No se encontró un token de autenticación en la sesión móvil."
            );
        }

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Dashboard"
        );

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        System.Diagnostics.Debug.WriteLine(
            $"Authorization configurado: {solicitud.Headers.Authorization is not null}"
        );

        using var respuesta = await _httpClient.SendAsync(solicitud);

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "La API rechazó el token JWT enviado por la aplicación móvil."
            );
        }

        respuesta.EnsureSuccessStatusCode();

        var resultado =
            await respuesta.Content.ReadFromJsonAsync<DashboardDto>();

        return resultado ?? throw new HttpRequestException(
            "La API no devolvió información válida del Dashboard."
        );
    }
}
