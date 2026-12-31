using ExpedienT.Mobile.Models.Documentos;
using ExpedienT.Mobile.Services.Autenticacion;
using Microsoft.Maui.Storage;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ExpedienT.Mobile.Services.Documentos;

public class DocumentoService
{
    private readonly HttpClient _httpClient;
    private readonly AuthService _authService;

    public DocumentoService(
        HttpClient httpClient,
        AuthService authService)
    {
        _httpClient = httpClient;
        _authService = authService;
    }

    private string ObtenerToken()
    {
        var sesion = _authService.SesionActual;

        if (sesion is null || string.IsNullOrWhiteSpace(sesion.Token))
            throw new UnauthorizedAccessException(
                "No se encontró una sesión autenticada.");

        return sesion.Token;
    }

    private HttpRequestMessage CrearSolicitud(
        HttpMethod metodo,
        string endpoint)
    {
        var solicitud = new HttpRequestMessage(metodo, endpoint);

        solicitud.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", ObtenerToken());

        return solicitud;
    }

    private static async Task ValidarRespuestaAsync(
        HttpResponseMessage respuesta,
        string mensajeError)
    {
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            throw new UnauthorizedAccessException(
                "La sesión ha expirado o la API rechazó la autenticación.");

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
            throw new KeyNotFoundException(
                "No se encontró el documento solicitado.");

        if (!respuesta.IsSuccessStatusCode)
        {
            var detalle = await respuesta.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                string.IsNullOrWhiteSpace(detalle)
                    ? mensajeError
                    : detalle);
        }
    }

    public async Task<List<DocumentoDto>> ObtenerDocumentosPorExpedienteAsync(
        int idExpediente)
    {
        if (idExpediente <= 0)
            throw new ArgumentException(
                "El identificador del expediente no es válido.");

        using var solicitud = CrearSolicitud(
            HttpMethod.Get,
            $"api/Documentos/expediente/{idExpediente}");

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible consultar los documentos.");

        var documentos =
            await respuesta.Content.ReadFromJsonAsync<List<DocumentoDto>>();

        return documentos ?? new List<DocumentoDto>();
    }

    public async Task<DocumentoDto> ObtenerDocumentoPorIdAsync(
        int idDocumento)
    {
        if (idDocumento <= 0)
            throw new ArgumentException(
                "El identificador del documento no es válido.");

        using var solicitud = CrearSolicitud(
            HttpMethod.Get,
            $"api/Documentos/{idDocumento}");

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible consultar el documento.");

        var documento =
            await respuesta.Content.ReadFromJsonAsync<DocumentoDto>();

        return documento ??
            throw new HttpRequestException(
                "La API no devolvió información válida del documento.");
    }

    public async Task<DocumentoDto> CrearDocumentoAsync(
        CrearDocumentoDto datos,
        FileResult archivo)
    {
        if (datos.IdExpediente <= 0 || datos.IdCategoria <= 0)
            throw new ArgumentException(
                "El expediente y la categoría son obligatorios.");

        if (archivo is null)
            throw new ArgumentException(
                "Debe seleccionar un archivo.");

        var extension = Path.GetExtension(archivo.FileName);

        var extensionesPermitidas = new[]
        {
            ".pdf", ".jpg", ".jpeg", ".png"
        };

        if (!extensionesPermitidas.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "El formato del archivo no está permitido.");
        }

        using var contenido = new MultipartFormDataContent();

        contenido.Add(
            new StringContent(datos.IdExpediente.ToString()),
            nameof(datos.IdExpediente));

        contenido.Add(
            new StringContent(datos.IdCategoria.ToString()),
            nameof(datos.IdCategoria));

        if (!string.IsNullOrWhiteSpace(datos.Descripcion))
        {
            contenido.Add(
                new StringContent(datos.Descripcion),
                nameof(datos.Descripcion));
        }

        if (datos.FechaVencimiento.HasValue)
        {
            contenido.Add(
                new StringContent(
                    datos.FechaVencimiento.Value.ToString(
                        "O",
                        CultureInfo.InvariantCulture)),
                nameof(datos.FechaVencimiento));
        }

        await using var flujo = await archivo.OpenReadAsync();

        using var contenidoArchivo = new StreamContent(flujo);

        if (!string.IsNullOrWhiteSpace(archivo.ContentType))
        {
            contenidoArchivo.Headers.ContentType =
                MediaTypeHeaderValue.Parse(archivo.ContentType);
        }

        contenido.Add(
            contenidoArchivo,
            "archivo",
            Path.GetFileName(archivo.FileName));

        using var solicitud = CrearSolicitud(
            HttpMethod.Post,
            "api/Documentos");

        solicitud.Content = contenido;

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible cargar el documento.");

        var documento =
            await respuesta.Content.ReadFromJsonAsync<DocumentoDto>();

        return documento ??
            throw new HttpRequestException(
                "La API no devolvió información del documento registrado.");
    }

    public async Task ActualizarDocumentoAsync(
        int idDocumento,
        ActualizarDocumentoDto datos)
    {
        if (idDocumento <= 0)
            throw new ArgumentException(
                "El identificador del documento no es válido.");

        using var solicitud = CrearSolicitud(
            HttpMethod.Put,
            $"api/Documentos/{idDocumento}");

        solicitud.Content = JsonContent.Create(datos);

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible actualizar el documento.");
    }

    public async Task<ArchivoDocumentoDto> DescargarDocumentoAsync(
        int idDocumento)
    {
        if (idDocumento <= 0)
            throw new ArgumentException(
                "El identificador del documento no es válido.");

        using var solicitud = CrearSolicitud(
            HttpMethod.Get,
            $"api/Documentos/{idDocumento}/descargar");

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible descargar el documento.");

        var nombreArchivo =
            respuesta.Content.Headers.ContentDisposition?.FileNameStar
            ?? respuesta.Content.Headers.ContentDisposition?.FileName
            ?? $"documento_{idDocumento}";

        nombreArchivo = nombreArchivo.Trim('"');

        return new ArchivoDocumentoDto
        {
            Contenido = await respuesta.Content.ReadAsByteArrayAsync(),
            NombreArchivo = nombreArchivo,
            TipoContenido =
                respuesta.Content.Headers.ContentType?.MediaType
                ?? "application/octet-stream"
        };
    }

    public async Task EliminarDocumentoAsync(int idDocumento)
    {
        if (idDocumento <= 0)
            throw new ArgumentException(
                "El identificador del documento no es válido.");

        using var solicitud = CrearSolicitud(
            HttpMethod.Delete,
            $"api/Documentos/{idDocumento}");

        using var respuesta = await _httpClient.SendAsync(solicitud);

        await ValidarRespuestaAsync(
            respuesta,
            "No fue posible eliminar el documento.");
    }
}
