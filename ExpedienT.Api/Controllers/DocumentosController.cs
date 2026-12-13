
using System.Security.Claims;
using ExpedienT.Core.DTOs.Documentos;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentosController : ControllerBase
{
    private readonly IDocumentoRepository _documentoRepository;
    private readonly IHistorialRepository _historialRepository;
    private readonly IArchivoStorageService _archivoStorage;
    private readonly IConfiguration _configuration;

    private static readonly HashSet<string> ExtensionesPermitidas =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".jpg",
            ".jpeg",
            ".png"
        };

    public DocumentosController(
        IDocumentoRepository documentoRepository,
        IHistorialRepository historialRepository,
        IArchivoStorageService archivoStorage,
        IConfiguration configuration)
    {
        _documentoRepository = documentoRepository;
        _historialRepository = historialRepository;
        _archivoStorage = archivoStorage;
        _configuration = configuration;
    }

    // 1. Obtener documentos de un expediente
    [HttpGet("expediente/{idExpediente:int}")]
    public async Task<IActionResult> ObtenerDocumentosPorExpediente(
        int idExpediente)
    {
        if (idExpediente <= 0)
            return BadRequest("El identificador del expediente no es válido.");

        var documentos = await _documentoRepository
            .ObtenerDocumentosPorExpedienteAsync(idExpediente);

        var resultado = documentos.Select(MapearDocumento);

        return Ok(resultado);
    }

    // 2. Obtener documento por ID
    [HttpGet("{idDocumento:int}")]
    public async Task<IActionResult> ObtenerDocumentoPorId(int idDocumento)
    {
        if (idDocumento <= 0)
            return BadRequest("El identificador del documento no es válido.");

        var documento = await _documentoRepository
            .ObtenerDocumentoPorIdAsync(idDocumento);

        if (documento is null)
            return NotFound("No se encontró el documento solicitado.");

        return Ok(MapearDocumento(documento));
    }

    // 3. Cargar documento
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CrearDocumento(
        [FromForm] CrearDocumentoDto datos,
        [FromForm] IFormFile? archivo)
    {
        if (datos.IdExpediente <= 0 || datos.IdCategoria <= 0)
            return BadRequest("El expediente y la categoría son obligatorios.");

        if (archivo is null || archivo.Length == 0)
            return BadRequest("Debe seleccionar un archivo válido.");

        var extension = Path.GetExtension(archivo.FileName);

        if (!ExtensionesPermitidas.Contains(extension))
            return BadRequest("El formato del archivo no está permitido.");

        var tamanoMaximo = _configuration.GetValue<long>(
            "AlmacenamientoDocumentos:TamanoMaximoBytes",
            20 * 1024 * 1024
        );

        if (archivo.Length > tamanoMaximo)
            return BadRequest(
                $"El archivo supera el tamaño máximo permitido de {tamanoMaximo / (1024 * 1024)} MB.");

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var documento = new Documento
        {
            IdExpediente = datos.IdExpediente,
            IdCategoria = datos.IdCategoria,
            NombreArchivo = Path.GetFileName(archivo.FileName),
            TipoArchivo = extension.TrimStart('.').ToLowerInvariant(),
            TamanoBytes = archivo.Length,
            Descripcion = datos.Descripcion,
            FechaVencimiento = datos.FechaVencimiento,
            IdUsuario = idUsuario
        };

        string? rutaRelativa = null;

        try
        {
            await using var contenido = archivo.OpenReadStream();

            rutaRelativa = await _archivoStorage.GuardarAsync(
                contenido,
                extension
            );

            documento.RutaArchivo = rutaRelativa;

            documento.IdDocumento = await _documentoRepository
                .CrearDocumentoAsync(documento);
        }
        catch
        {
            if (rutaRelativa is not null)
            {
                try
                {
                    await _archivoStorage.EliminarAsync(rutaRelativa);
                }
                catch
                {
                    // Se conserva la excepción original.
                }
            }

            throw;
        }

        // Registrar historial después de guardar el documento.
        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = documento.IdExpediente,
            Accion = "Documento cargado",
            Detalle = $"Se cargó el documento {documento.NombreArchivo}."
        });

        return CreatedAtAction(
            nameof(ObtenerDocumentoPorId),
            new { idDocumento = documento.IdDocumento },
            MapearDocumento(documento)
        );
    }

    // 4. Descargar documento
    [HttpGet("{idDocumento:int}/descargar")]
    public async Task<IActionResult> DescargarDocumento(int idDocumento)
    {
        if (idDocumento <= 0)
            return BadRequest("El identificador del documento no es válido.");

        var documento = await _documentoRepository
            .ObtenerDocumentoPorIdAsync(idDocumento);

        if (documento is null)
            return NotFound("No se encontró el documento solicitado.");

        var archivo = await _archivoStorage.ObtenerAsync(documento.RutaArchivo);

        if (archivo is null)
            return NotFound("El archivo físico no está disponible.");

        var tipoContenido = ObtenerTipoContenido(documento.TipoArchivo);

        return File(
            archivo,
            tipoContenido,
            documento.NombreArchivo
        );
    }

    // 5. Actualizar metadatos
    [HttpPut("{idDocumento:int}")]
    public async Task<IActionResult> ActualizarDocumento(
        int idDocumento,
        [FromBody] ActualizarDocumentoDto datos)
    {
        if (idDocumento <= 0)
            return BadRequest("El identificador del documento no es válido.");

        if (datos.IdCategoria <= 0 ||
            string.IsNullOrWhiteSpace(datos.NombreArchivo) ||
            datos.NombreArchivo.Length > 200)
        {
            return BadRequest("Los datos del documento no son válidos.");
        }

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var documentoExistente = await _documentoRepository
            .ObtenerDocumentoPorIdAsync(idDocumento);

        if (documentoExistente is null)
            return NotFound("No se encontró el documento solicitado.");

        documentoExistente.IdCategoria = datos.IdCategoria;
        documentoExistente.NombreArchivo = datos.NombreArchivo.Trim();
        documentoExistente.Descripcion = datos.Descripcion;
        documentoExistente.FechaVencimiento = datos.FechaVencimiento;

        var actualizado = await _documentoRepository
            .ActualizarDocumentoAsync(documentoExistente);

        if (!actualizado)
            return NotFound("No se pudo actualizar el documento.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = documentoExistente.IdExpediente,
            Accion = "Documento actualizado",
            Detalle = $"Se actualizaron los metadatos del documento {documentoExistente.NombreArchivo}."
        });

        return NoContent();
    }

    // 6. Eliminar documento
    [HttpDelete("{idDocumento:int}")]
    public async Task<IActionResult> EliminarDocumento(int idDocumento)
    {
        if (idDocumento <= 0)
            return BadRequest("El identificador del documento no es válido.");

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var documento = await _documentoRepository.ObtenerDocumentoPorIdAsync(idDocumento);

        if (documento is null)
            return NotFound("No se encontró el documento solicitado.");

        var eliminado = await _documentoRepository.EliminarDocumentoAsync(idDocumento);

        if (!eliminado)
            return NotFound("No se pudo eliminar el documento.");

        await _historialRepository.RegistrarHistorialAsync(new Historial
        {
            IdUsuario = idUsuario,
            IdExpediente = documento.IdExpediente,
            Accion = "Documento eliminado",
            Detalle = $"Se eliminó el documento {documento.NombreArchivo}."
        });

        await _archivoStorage.EliminarAsync(documento.RutaArchivo);

        return NoContent();
    }

    // Métodos auxiliares
    private static DocumentoDto MapearDocumento(Documento documento)
    {
        return new DocumentoDto
        {
            IdDocumento = documento.IdDocumento,
            IdExpediente = documento.IdExpediente,
            IdCategoria = documento.IdCategoria,
            NombreArchivo = documento.NombreArchivo,
            TipoArchivo = documento.TipoArchivo,
            TamanoBytes = documento.TamanoBytes,
            Descripcion = documento.Descripcion,
            FechaCarga = documento.FechaCarga,
            FechaVencimiento = documento.FechaVencimiento
        };
    }

    private static string ObtenerTipoContenido(string extension)
    {
        return extension.ToLowerInvariant() switch
        {
            "pdf" => "application/pdf",
            "jpg" or "jpeg" => "image/jpeg",
            "png" => "image/png",
            _ => "application/octet-stream"
        };
    }
}
