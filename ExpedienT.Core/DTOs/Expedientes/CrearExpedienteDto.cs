namespace ExpedienT.Core.DTOs.Expedientes;

public class CrearExpedienteDto
{
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Identificacion { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public string Departamento { get; set; } = string.Empty;

    public string Cargo { get; set; } = string.Empty;

    public DateTime FechaIngreso { get; set; }

    public int IdInstitucion { get; set; }
}
