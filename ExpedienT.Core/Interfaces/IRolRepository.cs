using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IRolRepository
{
    Task<IEnumerable<Rol>> ObtenerRolesAsync();
    Task<Rol?> ObtenerRolPorIdAsync(int idRol);
}
