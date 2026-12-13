using System.ComponentModel.DataAnnotations;

namespace ExpedienT.Core.DTOs.Usuarios;

public class CrearUsuarioDto
{
    [Required]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Contrasena { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int IdRol { get; set; }

    [Range(1, int.MaxValue)]
    public int IdInstitucion { get; set; }
}