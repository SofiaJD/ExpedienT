using ExpedienT.Mobile.Models.Categorias;
using ExpedienT.Mobile.Services.Autenticacion;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Categorias;

public class CategoriaService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public CategoriaService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    public async Task<List<CategoriaDto>> ObtenerCategoriasAsync()
    {
        var sesion = _authService.SesionActual;

        if (sesion is null || string.IsNullOrWhiteSpace(sesion.Token))
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Categorias");

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", sesion.Token);

        using var respuesta = await _httpClient.SendAsync(solicitud);

        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            throw new UnauthorizedAccessException(
                "La API rechazó el token de autenticación.");

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(detalle)
                    ? "No fue posible consultar las categorías."
                    : detalle);
        }

        var categorias =
            await respuesta.Content.ReadFromJsonAsync<List<CategoriaDto>>();

        return categorias ?? new List<CategoriaDto>();
    }
}
