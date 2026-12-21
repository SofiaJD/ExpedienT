using ExpedienT.Mobile.Models.Notificaciones;
using ExpedienT.Mobile.Services.Autenticacion;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Notificaciones;

public class NotificacionService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public NotificacionService(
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

    // Consultar las notificaciones del usuario
    public async Task<List<NotificacionDto>>
        ObtenerNotificacionesAsync()
    {
        using var solicitud = new HttpRequestMessage(
            HttpMethod.Get,
            "api/Notificaciones");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);

        var notificaciones =
            await respuesta.Content
                .ReadFromJsonAsync<List<NotificacionDto>>();

        return notificaciones ??
            new List<NotificacionDto>();
    }

    // Marcar una notificación como leída
    public async Task MarcarComoLeidaAsync(
        int idNotificacion)
    {
        if (idNotificacion <= 0)
        {
            throw new ArgumentException(
                "El identificador de la notificación no es válido.");
        }

        using var solicitud = new HttpRequestMessage(
            HttpMethod.Put,
            $"api/Notificaciones/{idNotificacion}/leer");

        solicitud.Headers.Authorization =
            ObtenerAutorizacion();

        using var respuesta =
            await _httpClient.SendAsync(solicitud);

        ValidarRespuesta(respuesta);
    }

    // Validar respuestas de la API
    private static void ValidarRespuesta(
        HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode)
            return;

        if (respuesta.StatusCode ==
            HttpStatusCode.Unauthorized)
        {
            throw new UnauthorizedAccessException(
                "La sesión ha expirado. Inicia sesión nuevamente.");
        }

        string mensaje = respuesta.StatusCode switch
        {
            HttpStatusCode.BadRequest =>
                "La solicitud enviada no es válida.",

            HttpStatusCode.Forbidden =>
                "No tienes permisos para realizar esta operación.",

            HttpStatusCode.NotFound =>
                "La notificación no está disponible o ya fue leída.",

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