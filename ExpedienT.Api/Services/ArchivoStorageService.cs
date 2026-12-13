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
        extension = extension.ToLowerInvariant();

        if (!ExtensionesPermitidas.Contains(extension))
        {
            throw new InvalidOperationException("El formato del archivo no está permitido.");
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
            FileShare.Read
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
}
