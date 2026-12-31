namespace ExpedienT.Mobile.Models.Dashboard;

public class ActividadRecienteDto
{
    public int IdHistorial { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? Detalle { get; set; }
    public DateTime Fecha { get; set; }
    public string? Persona { get; set; }
}
