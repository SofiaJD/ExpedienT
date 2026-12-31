namespace ExpedienT.Core.Entities;

public class Notificacion
{
    public int IdNotificacion { get; set; }
    public int IdUsuario { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "No leida";
}
