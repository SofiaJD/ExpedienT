using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IDocumentoRepository
{
    Task<IEnumerable<Documento>> ObtenerDocumentosPorExpedienteAsync(int idExpediente);
    Task<Documento?> ObtenerDocumentoPorIdAsync(int idDocumento);
    Task<int> CrearDocumentoAsync(Documento documento);
    Task<bool> ActualizarDocumentoAsync(Documento documento);
    Task<bool> EliminarDocumentoAsync(int idDocumento);
}
