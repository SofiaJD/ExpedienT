using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface IUsuarioAutenticacionRepository
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);
}