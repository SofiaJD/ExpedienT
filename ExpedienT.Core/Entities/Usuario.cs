namespace ExpedienT.Core.Entities;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public int IdInstitucion { get; set; }
    public bool Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
}
