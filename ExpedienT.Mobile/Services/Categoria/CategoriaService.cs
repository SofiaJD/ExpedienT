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

    // Obtener el token de la sesión actual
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

    // Consultar todas las categorías
    public async Task<List<CategoriaDto>> ObtenerCategoriasAsync()
    {
        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Categorias");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);

        var categorias =
            await respuesta.Content
                .ReadFromJsonAsync<List<CategoriaDto>>();

        return categorias ?? new List<CategoriaDto>();
    }

    // Consultar una categoría por su identificador
    public async Task<CategoriaDto> ObtenerCategoriaPorIdAsync(
        int idCategoria)
    {
        if (idCategoria <= 0)
        {
            throw new ArgumentException(
                "El identificador de la categoría no es válido.");
        }

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/Categorias/{idCategoria}");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);

        var categoria =
            await respuesta.Content
                .ReadFromJsonAsync<CategoriaDto>();

        return categoria ??
            throw new InvalidOperationException(
                "No se pudo obtener la categoría.");
    }

    // Registrar una nueva categoría
    public async Task CrearCategoriaAsync(
        string nombreCategoria,
        string? descripcion)
    {
        ValidarDatos(nombreCategoria, descripcion);

        var datos = new
        {
            NombreCategoria = nombreCategoria.Trim(),

            Descripcion =
                string.IsNullOrWhiteSpace(descripcion)
                    ? null
                    : descripcion.Trim()
        };

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Post,
            "api/Categorias");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);
    }

    // Actualizar una categoría existente
    public async Task ActualizarCategoriaAsync(
        int idCategoria,
        string nombreCategoria,
        string? descripcion)
    {
        if (idCategoria <= 0)
        {
            throw new ArgumentException(
                "El identificador de la categoría no es válido.");
        }

        ValidarDatos(nombreCategoria, descripcion);

        var datos = new
        {
            NombreCategoria = nombreCategoria.Trim(),

            Descripcion =
                string.IsNullOrWhiteSpace(descripcion)
                    ? null
                    : descripcion.Trim()
        };

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Categorias/{idCategoria}");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);
    }

    // Validar los campos antes de enviarlos a la API
    private static void ValidarDatos(
        string nombreCategoria,
        string? descripcion)
    {
        if (string.IsNullOrWhiteSpace(nombreCategoria))
        {
            throw new ArgumentException(
                "El nombre de la categoría es obligatorio.");
        }

        if (nombreCategoria.Trim().Length > 100)
        {
            throw new ArgumentException(
                "El nombre no puede superar los 100 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(descripcion) &&
            descripcion.Trim().Length > 250)
        {
            throw new ArgumentException(
                "La descripción no puede superar los 250 caracteres.");
        }
    }

    // Validar las respuestas de la API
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
                "No se encontró el recurso solicitado.",

            HttpStatusCode.Conflict =>
                "Existe un conflicto con los datos registrados.",

            HttpStatusCode.InternalServerError =>
                "Se produjo un error interno en el servidor.",

            _ => "No fue posible completar la operación."
        };

        throw new HttpRequestException(
            mensaje,
            null,
            respuesta.StatusCode);
    }
}