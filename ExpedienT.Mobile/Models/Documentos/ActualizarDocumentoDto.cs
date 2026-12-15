namespace ExpedienT.Mobile.Models.Documentos;

public class ActualizarDocumentoDto
{
    public int IdCategoria { get; set; }
    public string NombreArchivo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime? FechaVencimiento { get; set; }
}
