namespace ExpedienT.Core.Entities;

public class Documento
{
    public int IdDocumento { get; set; }
    public int IdExpediente { get; set; }
    public int IdCategoria { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public string TipoArchivo { get; set; } = string.Empty;
    public string RutaArchivo { get; set; } = string.Empty;
    public long? TamanoBytes { get; set; }
    public string? Descripcion { get; set; }
    public DateTime FechaCarga { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public int IdUsuario { get; set; }
}
