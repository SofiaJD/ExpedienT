using ExpedienT.Core.DTOs.Notificaciones;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class NotificacionService
{
    private readonly INotificacionRepository _notificacionRepository;

    public NotificacionService(INotificacionRepository notificacionRepository)
    {
        _notificacionRepository = notificacionRepository;
    }

    public async Task<IEnumerable<NotificacionDto>>
        ObtenerNotificacionesPorUsuarioAsync(int idUsuario)
    {
        var notificaciones =
            await _notificacionRepository.ObtenerNotificacionesPorUsuarioAsync(idUsuario);

        return notificaciones.Select(n => new NotificacionDto
        {
            IdNotificacion = n.IdNotificacion,
            Mensaje = n.Mensaje,
            Fecha = n.Fecha,
            Estado = n.Estado
        });
    }

    public async Task<int> CrearNotificacionAsync(int idUsuario, string mensaje)
    {
        if (idUsuario <= 0)
            throw new ArgumentException("El usuario no es válido.");

        if (string.IsNullOrWhiteSpace(mensaje))
            throw new ArgumentException("El mensaje es obligatorio.");

        mensaje = mensaje.Trim();

        if (mensaje.Length > 300)
            throw new ArgumentException("El mensaje no puede superar los 300 caracteres.");

        var notificacion = new Notificacion
        {
            IdUsuario = idUsuario,
            Mensaje = mensaje
        };

        return await _notificacionRepository.CrearNotificacionAsync(notificacion);
    }

    public Task<bool> MarcarNotificacionComoLeidaAsync(int idNotificacion, int idUsuario)
    {
        return _notificacionRepository.MarcarNotificacionComoLeidaAsync(idNotificacion, idUsuario);
    }
}
