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
    private readonly ILogger<DocumentosController> _logger;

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
        IConfiguration configuration,
        ILogger<DocumentosController> logger)
    {
        _documentoRepository = documentoRepository;
        _historialRepository = historialRepository;
        _archivoStorage = archivoStorage;
        _configuration = configuration;
        _logger = logger;
    }

    // 1. Obtener documentos de un expediente
    [HttpGet("expediente/{idExpediente:int}")]
    public async Task<IActionResult> ObtenerDocumentosPorExpediente(int idExpediente)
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
    [RequestSizeLimit(25 * 1024 * 1024)]
    public async Task<IActionResult> CrearDocumento(
        [FromForm] CrearDocumentoDto datos,
        [FromForm] IFormFile? archivo)
    {
        if (datos is null || datos.IdExpediente <= 0 || datos.IdCategoria <= 0)
            return BadRequest("El expediente y la categoría son obligatorios.");

        if (archivo is null || archivo.Length == 0)
            return BadRequest("Debe seleccionar un archivo válido.");

        var extension = Path.GetExtension(archivo.FileName);

        if (string.IsNullOrWhiteSpace(extension) || !ExtensionesPermitidas.Contains(extension))
            return BadRequest("El formato del archivo no está permitido. Solo se admiten PDF, JPG, JPEG y PNG.");

        var tamanoMaximo = _configuration.GetValue<long>(
            "AlmacenamientoDocumentos:TamanoMaximoBytes",
            20 * 1024 * 1024
        );

        if (archivo.Length > tamanoMaximo)
            return BadRequest(
                $"El archivo supera el tamaño máximo permitido de {tamanoMaximo / (1024 * 1024)} MB.");

        var nombreLimpio = LimpiarNombreArchivo(Path.GetFileName(archivo.FileName));
        if (string.IsNullOrWhiteSpace(nombreLimpio) || nombreLimpio.Length > 200)
            return BadRequest("El nombre del archivo no es válido.");

        var usuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(usuarioClaim, out var idUsuario) || idUsuario <= 0)
            return Unauthorized("No se pudo identificar al usuario autenticado.");

        var documento = new Documento
        {
            IdExpediente = datos.IdExpediente,
            IdCategoria = datos.IdCategoria,
            NombreArchivo = nombreLimpio,
            TipoArchivo = extension.TrimStart('.').ToLowerInvariant(),
            TamanoBytes = archivo.Length,
            Descripcion = datos.Descripcion?.Trim(),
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
        catch (InvalidOperationException ex)
        {
            if (rutaRelativa is not null)
            {
                await IntentarEliminarArchivoAsync(rutaRelativa);
            }

            return BadRequest(ex.Message);
        }
        catch
        {
            if (rutaRelativa is not null)
            {
                await IntentarEliminarArchivoAsync(rutaRelativa);
            }

            throw;
        }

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
        var nombreDescarga = LimpiarNombreArchivo(documento.NombreArchivo);

        return File(
            archivo,
            tipoContenido,
            fileDownloadName: nombreDescarga,
            enableRangeProcessing: true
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

        if (datos is null ||
            datos.IdCategoria <= 0 ||
            string.IsNullOrWhiteSpace(datos.NombreArchivo) ||
            datos.NombreArchivo.Trim().Length > 200)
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
        documentoExistente.NombreArchivo = LimpiarNombreArchivo(datos.NombreArchivo.Trim());
        documentoExistente.Descripcion = datos.Descripcion?.Trim();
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

        await IntentarEliminarArchivoAsync(documento.RutaArchivo);

        return NoContent();
    }

    // Métodos auxiliares
    private async Task IntentarEliminarArchivoAsync(string rutaRelativa)
    {
        try
        {
            await _archivoStorage.EliminarAsync(rutaRelativa);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo eliminar el archivo físico {Ruta}.", rutaRelativa);
        }
    }

    private static string LimpiarNombreArchivo(string nombre)
    {
        var sinCaracteresInvalidos = string.Concat(
            nombre.Where(c => !Path.GetInvalidFileNameChars().Contains(c))
        ).Trim();

        return string.IsNullOrWhiteSpace(sinCaracteresInvalidos)
            ? "documento"
            : sinCaracteresInvalidos;
    }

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
