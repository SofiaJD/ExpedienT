namespace ExpedienT.Core.DTOs.Historial;

public class HistorialDto
{
    public int IdHistorial { get; set; }
    public int IdUsuario { get; set; }
    public string? NombreUsuario { get; set; }
    public int? IdExpediente { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public DateTime Fecha { get; set; }
}
