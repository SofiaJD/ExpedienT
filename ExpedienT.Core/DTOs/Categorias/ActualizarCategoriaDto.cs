using System.ComponentModel.DataAnnotations;

namespace ExpedienT.Core.DTOs.Categorias;

public class ActualizarCategoriaDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100)]
    public string NombreCategoria { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descripcion { get; set; }
}