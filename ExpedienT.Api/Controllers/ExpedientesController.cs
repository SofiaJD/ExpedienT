using System.Security.Claims;
using ExpedienT.Core.DTOs.Expedientes;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> CrearExpediente([FromBody] CrearExpedienteDto dto)
    {
        var errorValidacion = ValidarDatosExpediente(
            dto.Codigo,
            dto.Nombre,
            dto.Identificacion,
            dto.IdInstitucion
        );

        if (errorValidacion is not null)
            return BadRequest(errorValidacion);

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var codigoLimpio = dto.Codigo.Trim();

        var expediente = new Expediente
        {
            Codigo = codigoLimpio,
            Nombre = dto.Nombre.Trim(),
            Identificacion = dto.Identificacion.Trim(),
            Correo = dto.Correo?.Trim(),
            Telefono = dto.Telefono?.Trim(),
            Departamento = dto.Departamento?.Trim(),
            Cargo = dto.Cargo?.Trim(),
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
            Detalle = $"Se creó el expediente {codigoLimpio}."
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
        [FromBody] ActualizarExpedienteDto dto)
    {
        if (id <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var errorValidacion = ValidarDatosExpediente(
            dto.Codigo,
            dto.Nombre,
            dto.Identificacion,
            idInstitucion: 1
        );

        if (errorValidacion is not null)
            return BadRequest(errorValidacion);

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var expedienteExistente = await _expedienteRepository.ObtenerExpedientePorIdAsync(id);
        if (expedienteExistente is null)
            return NotFound("No se encontró el expediente.");

        var codigoLimpio = dto.Codigo.Trim();

        var expediente = new Expediente
        {
            IdExpediente = id,
            Codigo = codigoLimpio,
            Nombre = dto.Nombre.Trim(),
            Identificacion = dto.Identificacion.Trim(),
            Correo = dto.Correo?.Trim(),
            Telefono = dto.Telefono?.Trim(),
            Departamento = dto.Departamento?.Trim(),
            Cargo = dto.Cargo?.Trim(),
            FechaIngreso = dto.FechaIngreso,
            IdInstitucion = expedienteExistente.IdInstitucion,
            IdUsuario = expedienteExistente.IdUsuario
        };

        var actualizado = await _expedienteRepository.ActualizarExpedienteAsync(expediente);

        if (!actualizado)
            return NotFound("No se encontró el expediente.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = id,
            Accion = "Expediente actualizado",
            Detalle = $"Se actualizaron los datos del expediente {codigoLimpio}."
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

        var expediente = await _expedienteRepository.ObtenerExpedientePorIdAsync(id);
        if (expediente is null)
            return NotFound("No se encontró un expediente activo con ese identificador.");

        var eliminado = await _expedienteRepository.EliminarExpedienteAsync(id);

        if (!eliminado)
            return NotFound("No se encontró un expediente activo con ese identificador.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = id,
            Accion = "Expediente eliminado",
            Detalle = $"Se desactivó el expediente {expediente.Codigo}."
        });

        return NoContent();
    }

    private static string? ValidarDatosExpediente(
        string? codigo,
        string? nombre,
        string? identificacion,
        int idInstitucion)
    {
        if (idInstitucion <= 0)
            return "Debe indicar una institución válida.";

        if (string.IsNullOrWhiteSpace(codigo) || codigo.Trim().Length > 50)
            return "El código del expediente es obligatorio y no debe superar los 50 caracteres.";

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 150)
            return "El nombre del expediente es obligatorio y no debe superar los 150 caracteres.";

        if (string.IsNullOrWhiteSpace(identificacion) || identificacion.Trim().Length > 50)
            return "La identificación es obligatoria y no debe superar los 50 caracteres.";

        return null;
    }
}
