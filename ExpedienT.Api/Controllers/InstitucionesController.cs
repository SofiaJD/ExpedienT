using ExpedienT.Api.Services;
using ExpedienT.Core.DTOs.Instituciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InstitucionesController : ControllerBase
{
    private readonly InstitucionService _institucionService;

    public InstitucionesController(InstitucionService institucionService)
    {
        _institucionService = institucionService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerInstituciones()
    {
        var instituciones = await _institucionService.ObtenerInstitucionesAsync();

        return Ok(instituciones);
    }

    [HttpGet("{idInstitucion:int}")]
    public async Task<IActionResult> ObtenerInstitucionPorId(
        int idInstitucion)
    {
        if (idInstitucion <= 0)
            return BadRequest("El identificador de la institución no es válido.");

        var institucion = await _institucionService.ObtenerInstitucionPorIdAsync(idInstitucion);

        if (institucion is null)
            return NotFound("La institución solicitada no existe.");

        return Ok(institucion);
    }

    [HttpPost]
    public async Task<IActionResult> CrearInstitucion(
        [FromBody] CrearInstitucionDto datos)
    {
        var idInstitucion = await _institucionService.CrearInstitucionAsync(datos);

        var institucion = await _institucionService.ObtenerInstitucionPorIdAsync(idInstitucion);

        return CreatedAtAction(
            nameof(ObtenerInstitucionPorId),
            new { idInstitucion },
            institucion
        );
    }

    [HttpPut("{idInstitucion:int}")]
    public async Task<IActionResult> ActualizarInstitucion(
        int idInstitucion,
        [FromBody] ActualizarInstitucionDto datos)
    {
        if (idInstitucion <= 0)
            return BadRequest("El identificador de la institución no es válido.");

        var actualizado = await _institucionService.ActualizarInstitucionAsync(idInstitucion, datos);

        if (!actualizado)
            return NotFound("La institución solicitada no existe.");

        return NoContent();
    }
}
