using ExpedienT.Core.DTOs.Instituciones;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class InstitucionService
{
    private readonly IInstitucionRepository _institucionRepository;

    public InstitucionService(IInstitucionRepository institucionRepository)
    {
        _institucionRepository = institucionRepository;
    }

    public async Task<IEnumerable<InstitucionDto>> ObtenerInstitucionesAsync()
    {
        var instituciones = await _institucionRepository.ObtenerInstitucionesAsync();

        return instituciones.Select(MapearInstitucion);
    }

    public async Task<InstitucionDto?> ObtenerInstitucionPorIdAsync(
        int idInstitucion)
    {
        var institucion = await _institucionRepository.ObtenerInstitucionPorIdAsync(idInstitucion);

        return institucion is null
            ? null
            : MapearInstitucion(institucion);
    }

    public async Task<int> CrearInstitucionAsync(CrearInstitucionDto datos)
    {
        var institucion = new Institucion
        {
            Nombre = datos.Nombre.Trim(),
            TipoInstitucion = datos.TipoInstitucion?.Trim(),
            Direccion = datos.Direccion?.Trim()
        };

        return await _institucionRepository.CrearInstitucionAsync(institucion);
    }

    public async Task<bool> ActualizarInstitucionAsync(
        int idInstitucion,
        ActualizarInstitucionDto datos)
    {
        var institucion = new Institucion
        {
            IdInstitucion = idInstitucion,
            Nombre = datos.Nombre.Trim(),
            TipoInstitucion = datos.TipoInstitucion?.Trim(),
            Direccion = datos.Direccion?.Trim(),
            Estado = datos.Estado
        };

        return await _institucionRepository.ActualizarInstitucionAsync(institucion);
    }

    private static InstitucionDto MapearInstitucion(
        Institucion institucion)
    {
        return new InstitucionDto
        {
            IdInstitucion = institucion.IdInstitucion,
            Nombre = institucion.Nombre,
            TipoInstitucion = institucion.TipoInstitucion,
            Direccion = institucion.Direccion,
            Estado = institucion.Estado
        };
    }
}
