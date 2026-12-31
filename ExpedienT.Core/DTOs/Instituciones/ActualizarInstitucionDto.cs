using System.ComponentModel.DataAnnotations;

namespace ExpedienT.Core.DTOs.Instituciones;

public class ActualizarInstitucionDto
{
    [Required(ErrorMessage = "El nombre de la institución es obligatorio.")]
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(80)]
    public string? TipoInstitucion { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }

    public bool Estado { get; set; }
}
