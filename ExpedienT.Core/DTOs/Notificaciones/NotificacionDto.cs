namespace ExpedienT.Core.DTOs.Notificaciones;

public class NotificacionDto
{
    public int IdNotificacion { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
}
