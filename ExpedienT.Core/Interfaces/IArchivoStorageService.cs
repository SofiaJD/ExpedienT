namespace ExpedienT.Core.Interfaces;

public interface IArchivoStorageService
{
    Task<string> GuardarAsync(Stream contenido, string extension);

    Task<Stream?> ObtenerAsync(string rutaRelativa);

    Task<bool> EliminarAsync(string rutaRelativa);
}
