using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IInstitucionRepository
{
    Task<IEnumerable<Institucion>> ObtenerInstitucionesAsync();
    Task<Institucion?> ObtenerInstitucionPorIdAsync(int idInstitucion);
    Task<int> CrearInstitucionAsync(Institucion institucion);
    Task<bool> ActualizarInstitucionAsync(Institucion institucion);
}
