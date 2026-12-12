using ExpedienT.Core.Entities;

namespace ExpedienT.Core.Interfaces;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> ObtenerCategoriasAsync();
    Task<Categoria?> ObtenerCategoriaPorIdAsync(int idCategoria);
    Task<int> CrearCategoriaAsync(Categoria categoria);
    Task<bool> ActualizarCategoriaAsync(Categoria categoria);
}
