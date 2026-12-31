using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IHistorialRepository
{
    Task<IEnumerable<Historial>> ObtenerHistorialPorExpedienteAsync(int idExpediente);
    Task<int> RegistrarHistorialAsync(Historial historial);
}
