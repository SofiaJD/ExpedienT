namespace ExpedienT.Mobile.Models.Autenticacion;

public class LoginRequestDto
{
    public string Correo { get; set; } = string.Empty;

    public string Contrasena { get; set; } = string.Empty;
}
