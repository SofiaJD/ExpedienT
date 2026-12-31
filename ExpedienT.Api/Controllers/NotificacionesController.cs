using ExpedienT.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificacionesController : ControllerBase
{
    private readonly NotificacionService _notificacionService;

    public NotificacionesController(NotificacionService notificacionService)
    {
        _notificacionService = notificacionService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerNotificaciones()
    {
        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

        var notificaciones =  await _notificacionService.ObtenerNotificacionesPorUsuarioAsync(idUsuario);

        return Ok(notificaciones);
    }

    [HttpPut("{idNotificacion:int}/leer")]
    public async Task<IActionResult> MarcarComoLeida(int idNotificacion)
    {
        if (idNotificacion <= 0)
            return BadRequest(new { mensaje = "El identificador no es válido." });

        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized(new { mensaje = "No se pudo identificar al usuario." });

        var resultado =
            await _notificacionService.MarcarNotificacionComoLeidaAsync(idNotificacion, idUsuario);

        if (!resultado)
        {
            return NotFound(new
            {
                mensaje = "La notificación no existe, no pertenece al usuario o ya fue leída."
            });
        }

        return Ok(new { mensaje = "Notificación marcada como leída." });
    }
}
