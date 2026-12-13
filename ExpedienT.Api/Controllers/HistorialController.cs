using ExpedienT.Core.DTOs.Historial;
using ExpedienT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HistorialController : ControllerBase
{
    private readonly IHistorialRepository _historialRepository;

    public HistorialController(IHistorialRepository historialRepository)
    {
        _historialRepository = historialRepository;
    }

    // Obtener historial de un expediente
    [HttpGet("expediente/{idExpediente:int}")]
    public async Task<IActionResult> ObtenerHistorialPorExpediente(int idExpediente)
    {
        if (idExpediente <= 0)
        {
            return BadRequest(
                "El identificador del expediente no es válido."
            );
        }

        var historial = await _historialRepository.ObtenerHistorialPorExpedienteAsync(idExpediente);

        var resultado = historial.Select(item => new HistorialDto
        {
            IdHistorial = item.IdHistorial,
            IdUsuario = item.IdUsuario,
            NombreUsuario = item.NombreUsuario,
            IdExpediente = item.IdExpediente,
            Accion = item.Accion,
            Detalle = item.Detalle,
            Fecha = item.Fecha
        });

        return Ok(resultado);
    }
}
