using ExpedienT.Core.DTOs.Categorias;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;

namespace ExpedienT.Api.Services;

public class CategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;

    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<IEnumerable<CategoriaDto>> ObtenerCategoriasAsync()
    {
        var categorias = await _categoriaRepository.ObtenerCategoriasAsync();

        return categorias.Select(MapearCategoria);
    }

    public async Task<CategoriaDto?> ObtenerCategoriaPorIdAsync(int idCategoria)
    {
        var categoria = await _categoriaRepository.ObtenerCategoriaPorIdAsync(idCategoria);

        return categoria is null ? null : MapearCategoria(categoria);
    }

    public async Task<int> CrearCategoriaAsync(CrearCategoriaDto datos)
    {
        var categoria = new Categoria
        {
            NombreCategoria = datos.NombreCategoria.Trim(),
            Descripcion = datos.Descripcion?.Trim()
        };

        return await _categoriaRepository.CrearCategoriaAsync(categoria);
    }

    public async Task<bool> ActualizarCategoriaAsync(
        int idCategoria,
        ActualizarCategoriaDto datos)
    {
        var categoria = new Categoria
        {
            IdCategoria = idCategoria,
            NombreCategoria = datos.NombreCategoria.Trim(),
            Descripcion = datos.Descripcion?.Trim()
        };

        return await _categoriaRepository.ActualizarCategoriaAsync(categoria);
    }

    private static CategoriaDto MapearCategoria(Categoria categoria)
    {
        return new CategoriaDto
        {
            IdCategoria = categoria.IdCategoria,
            NombreCategoria = categoria.NombreCategoria,
            Descripcion = categoria.Descripcion
        };
    }
}