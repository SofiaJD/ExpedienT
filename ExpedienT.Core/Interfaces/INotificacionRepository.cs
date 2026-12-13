
using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface INotificacionRepository
{
    Task<IEnumerable<Notificacion>> ObtenerNotificacionesPorUsuarioAsync(int idUsuario);

    Task<int> CrearNotificacionAsync(Notificacion notificacion);

    Task<bool> MarcarNotificacionComoLeidaAsync(int idNotificacion, int idUsuario);
}
