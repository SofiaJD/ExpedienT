using System.Security.Claims;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ExpedienT.Core.DTOs.Expedientes;

namespace ExpedienT.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpedientesController : ControllerBase
{
    private readonly IExpedienteRepository _expedienteRepository;

    public ExpedientesController(IExpedienteRepository expedienteRepository)
    {
        _expedienteRepository = expedienteRepository;
    }

    // GET: api/expedientes/institucion/1
    [HttpGet("institucion/{idInstitucion:int}")]
    public async Task<IActionResult> ObtenerPorInstitucion(int idInstitucion)
    {
        if (idInstitucion <= 0)
            return BadRequest("El identificador de la institución no es válido.");

        var expedientes = await _expedienteRepository.ObtenerExpedientesAsync(idInstitucion);

        return Ok(expedientes);
    }

    // GET: api/expedientes/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var expediente = await _expedienteRepository.ObtenerExpedientePorIdAsync(id);

        if (expediente is null)
            return NotFound("No se encontró el expediente.");

        return Ok(expediente);
    }

    // POST: api/expedientes
    [HttpPost]
    public async Task<IActionResult> Crear(CrearExpedienteDto dto)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioId, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var expediente = new Expediente
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Identificacion = dto.Identificacion,
            Departamento = dto.Departamento,
            Cargo = dto.Cargo,
            IdInstitucion = dto.IdInstitucion,
            IdUsuario = idUsuario
        };

        var idExpediente = await _expedienteRepository.CrearExpedienteAsync(expediente);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = idExpediente },
            new { idExpediente }
        );
    }

    // PUT: api/expedientes/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarExpedienteDto dto)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var expediente = new Expediente
        {
            IdExpediente = id,
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Identificacion = dto.Identificacion,
            Departamento = dto.Departamento,
            Cargo = dto.Cargo
        };

        var actualizado = await _expedienteRepository.ActualizarExpedienteAsync(expediente);

        if (!actualizado)
            return NotFound("No se encontró el expediente.");

        return NoContent();
    }

    // DELETE: api/expedientes/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var eliminado = await _expedienteRepository.EliminarExpedienteAsync(id);

        if (!eliminado)
            return NotFound("No se encontró un expediente activo con ese identificador.");

        return NoContent();
    }
}
