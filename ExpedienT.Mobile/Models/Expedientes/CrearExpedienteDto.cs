namespace ExpedienT.Mobile.Models.Expedientes;

public class CrearExpedienteDto
{
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Identificacion { get; set; } = string.Empty;

    public string? Departamento { get; set; }

    public string? Cargo { get; set; }

    public int IdInstitucion { get; set; }
}
