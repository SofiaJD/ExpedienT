using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IExpedienteRepository
{
    Task<IEnumerable<Expediente>> ObtenerExpedientesAsync(int idInstitucion);
    Task<Expediente?> ObtenerExpedientePorIdAsync(int idExpediente);
    Task<int> CrearExpedienteAsync(Expediente expediente);
    Task<bool> ActualizarExpedienteAsync(Expediente expediente);
    Task<bool> EliminarExpedienteAsync(int idExpediente);
}
