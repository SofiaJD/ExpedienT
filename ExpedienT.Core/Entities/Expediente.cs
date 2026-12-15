
namespace ExpedienT.Core.Entities;

public class Expediente
{
    public int IdExpediente { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Identificacion { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public string Departamento { get; set; } = string.Empty;

    public string Cargo { get; set; } = string.Empty;

    public DateTime? FechaIngreso { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string Estado { get; set; } = string.Empty;

    public int IdInstitucion { get; set; }

    public int IdUsuario { get; set; }
}
