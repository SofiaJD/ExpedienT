namespace ExpedienT.Core.Entities;

public class Historial
{
    public int IdHistorial { get; set; }
    public int IdUsuario { get; set; }
    public int IdExpediente { get; set; }
    public string Accion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}
