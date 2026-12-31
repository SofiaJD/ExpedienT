namespace ExpedienT.Mobile.Models.Documentos;

public class ArchivoDocumentoDto
{
    public byte[] Contenido { get; set; } = Array.Empty<byte>();
    public string NombreArchivo { get; set; } = string.Empty;
    public string TipoContenido { get; set; } = "application/octet-stream";
}
