using System.Security.Claims;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Core.DTOs.Expedientes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ExpedienT.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ExpedientesController : ControllerBase
{
    private readonly IExpedienteRepository _expedienteRepository;
    private readonly IHistorialRepository _historialRepository;

    public ExpedientesController(
        IExpedienteRepository expedienteRepository,
        IHistorialRepository historialRepository)
    {
        _expedienteRepository = expedienteRepository;
        _historialRepository = historialRepository;
    }

    // 1. Obtener expedientes por institución
    [HttpGet("institucion/{idInstitucion:int}")]
    public async Task<IActionResult> ObtenerExpedientesPorInstitucion(int idInstitucion)
    {
        if (idInstitucion <= 0)
            return BadRequest("El identificador de la institución no es válido.");

        var expedientes = await _expedienteRepository.ObtenerExpedientesAsync(idInstitucion);

        return Ok(expedientes);
    }

    // 2. Obtener expediente por ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerExpedientePorId(int id)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var expediente = await _expedienteRepository.ObtenerExpedientePorIdAsync(id);

        if (expediente is null)
            return NotFound("No se encontró el expediente.");

        return Ok(expediente);
    }

    // 3. Crear expediente
    [HttpPost]
    public async Task<IActionResult> CrearExpediente(CrearExpedienteDto dto)
    {
        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var expediente = new Expediente
        {
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Identificacion = dto.Identificacion,
            Correo = dto.Correo,
            Telefono = dto.Telefono,
            Departamento = dto.Departamento,
            Cargo = dto.Cargo,
            FechaIngreso = dto.FechaIngreso,
            IdInstitucion = dto.IdInstitucion,
            IdUsuario = idUsuario
        };

        var idExpediente = await _expedienteRepository.CrearExpedienteAsync(expediente);

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = idExpediente,
            Accion = "Expediente creado",
            Detalle = $"Se creó el expediente {dto.Codigo}."
        });

        return CreatedAtAction(
            nameof(ObtenerExpedientePorId),
            new { id = idExpediente },
            new { idExpediente }
        );
    }

    // 4. Actualizar expediente
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarExpediente(
        int id,
        ActualizarExpedienteDto dto)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var expediente = new Expediente
        {
            IdExpediente = id,
            Codigo = dto.Codigo,
            Nombre = dto.Nombre,
            Identificacion = dto.Identificacion,
            Correo = dto.Correo,
            Telefono = dto.Telefono,
            Departamento = dto.Departamento,
            Cargo = dto.Cargo,
            FechaIngreso = dto.FechaIngreso
        };

        var actualizado = await _expedienteRepository.ActualizarExpedienteAsync(expediente);

        if (!actualizado)
            return NotFound("No se encontró el expediente.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = id,
            Accion = "Expediente actualizado",
            Detalle = $"Se actualizaron los datos del expediente {dto.Codigo}."
        });

        return NoContent();
    }

    // 5. Eliminar expediente
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarExpediente(int id)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var eliminado = await _expedienteRepository.EliminarExpedienteAsync(id);

        if (!eliminado)
            return NotFound("No se encontró un expediente activo con ese identificador.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = id,
            Accion = "Expediente eliminado",
            Detalle = "Se desactivó el expediente."
        });

        return NoContent();
    }
}
