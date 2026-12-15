namespace ExpedienT.Mobile.Models.Expedientes;

public class ExpedienteDto
{
    public int IdExpediente { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public string? Departamento { get; set; }
    public string? Cargo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int IdInstitucion { get; set; }
}
