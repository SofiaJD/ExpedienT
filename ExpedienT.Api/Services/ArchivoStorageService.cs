using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class ArchivoStorageService : IArchivoStorageService
{
    private readonly string _rutaBase;

    private static readonly HashSet<string> ExtensionesPermitidas =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".jpg",
            ".jpeg",
            ".png"
        };

    public ArchivoStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var rutaConfigurada = configuration[
            "AlmacenamientoDocumentos:RutaBase"
        ] ?? "Almacenamiento/Documentos";

        _rutaBase = Path.GetFullPath(
            Path.IsPathRooted(rutaConfigurada)
                ? rutaConfigurada
                : Path.Combine(environment.ContentRootPath, rutaConfigurada)
        );
    }

    public async Task<string> GuardarAsync(Stream contenido, string extension)
    {
        ArgumentNullException.ThrowIfNull(contenido);

        extension = extension.Trim().ToLowerInvariant();

        if (!ExtensionesPermitidas.Contains(extension))
        {
            throw new InvalidOperationException("El formato del archivo no está permitido.");
        }

        if (contenido.CanSeek)
        {
            contenido.Position = 0;
        }

        var esValido = await ValidarFirmaArchivoAsync(contenido, extension);
        if (!esValido)
        {
            throw new InvalidOperationException(
                "El contenido del archivo no coincide con una firma válida para la extensión indicada."
            );
        }

        if (contenido.CanSeek)
        {
            contenido.Position = 0;
        }

        Directory.CreateDirectory(_rutaBase);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaCompleta = Path.Combine(_rutaBase, nombreArchivo);

        await using var archivo = new FileStream(
            rutaCompleta,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true
        );

        await contenido.CopyToAsync(archivo);

        return nombreArchivo;
    }

    public Task<Stream?> ObtenerAsync(string rutaRelativa)
    {
        var rutaCompleta = ObtenerRutaSegura(rutaRelativa);

        if (!File.Exists(rutaCompleta))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream archivo = new FileStream(
            rutaCompleta,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            useAsync: true
        );

        return Task.FromResult<Stream?>(archivo);
    }

    public Task<bool> EliminarAsync(string rutaRelativa)
    {
        var rutaCompleta = ObtenerRutaSegura(rutaRelativa);

        if (!File.Exists(rutaCompleta))
        {
            return Task.FromResult(false);
        }

        File.Delete(rutaCompleta);

        return Task.FromResult(true);
    }

    private string ObtenerRutaSegura(string rutaRelativa)
    {
        if (string.IsNullOrWhiteSpace(rutaRelativa) ||
            Path.IsPathRooted(rutaRelativa))
        {
            throw new InvalidOperationException("La ruta del documento no es válida.");
        }

        var rutaCompleta = Path.GetFullPath(Path.Combine(_rutaBase, rutaRelativa));

        var rutaPermitida = _rutaBase.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar
        ) + Path.DirectorySeparatorChar;

        if (!rutaCompleta.StartsWith(
                rutaPermitida,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("La ruta del documento no está permitida.");
        }

        return rutaCompleta;
    }

    private static async Task<bool> ValidarFirmaArchivoAsync(Stream stream, string extension)
    {
        var cabecera = new byte[8];
        var leidos = await stream.ReadAsync(cabecera.AsMemory(0, cabecera.Length));

        if (leidos < 4)
            return false;

        return extension switch
        {
            // %PDF-
            ".pdf" => cabecera[0] == 0x25 &&
                      cabecera[1] == 0x50 &&
                      cabecera[2] == 0x44 &&
                      cabecera[3] == 0x46,

            // FF D8 FF
            ".jpg" or ".jpeg" => cabecera[0] == 0xFF &&
                                 cabecera[1] == 0xD8 &&
                                 cabecera[2] == 0xFF,

            // 89 50 4E 47 0D 0A 1A 0A
            ".png" => leidos >= 8 &&
                      cabecera[0] == 0x89 &&
                      cabecera[1] == 0x50 &&
                      cabecera[2] == 0x4E &&
                      cabecera[3] == 0x47 &&
                      cabecera[4] == 0x0D &&
                      cabecera[5] == 0x0A &&
                      cabecera[6] == 0x1A &&
                      cabecera[7] == 0x0A,

            _ => false
        };
    }
}
