using System;

namespace ExpedienT.Mobile.Models.Usuarios;

public class UsuarioDto
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public int IdRol { get; set; }

    public int IdInstitucion { get; set; }

    public bool Estado { get; set; }

    public DateTime FechaCreacion { get; set; }
}