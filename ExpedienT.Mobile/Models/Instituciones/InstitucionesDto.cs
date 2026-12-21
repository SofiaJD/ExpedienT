namespace ExpedienT.Mobile.Models.Instituciones;

public class InstitucionDto
{
    public int IdInstitucion { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? TipoInstitucion { get; set; }

    public string? Direccion { get; set; }

    public bool Estado { get; set; }
}