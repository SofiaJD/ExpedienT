namespace ExpedienT.Mobile.Models.Autenticacion;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime FechaExpiracion { get; set; }

    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public int IdInstitucion { get; set; }
}
