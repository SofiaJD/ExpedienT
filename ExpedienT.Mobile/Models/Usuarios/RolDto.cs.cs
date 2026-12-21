namespace ExpedienT.Mobile.Models.Usuarios;

public class RolDto
{
    public int IdRol { get; set; }

    public string NombreRol { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    // Roles definidos en el script original de ExpedienT
    public static List<RolDto> ObtenerRoles()
    {
        return new List<RolDto>
        {
            new RolDto
            {
                IdRol = 1,
                NombreRol = "Administrador",
                Descripcion = "Administra el sistema."
            },

            new RolDto
            {
                IdRol = 2,
                NombreRol = "Gestor",
                Descripcion = "Gestiona expedientes y documentos."
            },

            new RolDto
            {
                IdRol = 3,
                NombreRol = "Consulta",
                Descripcion = "Consulta información autorizada."
            }
        };
    }
}