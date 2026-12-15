namespace ExpedienT.Mobile.Models.Documentos;

public class CrearDocumentoDto
{
    public int IdExpediente { get; set; }
    public int IdCategoria { get; set; }
    public string? Descripcion { get; set; }
    public DateTime? FechaVencimiento { get; set; }
}
