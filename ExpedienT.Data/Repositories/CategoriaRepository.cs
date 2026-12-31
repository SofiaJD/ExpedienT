using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CategoriaRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Categoria>> ObtenerCategoriasAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Categoria>(
            "dbo.sp_ObtenerCategorias",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<Categoria?> ObtenerCategoriaPorIdAsync(int idCategoria)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Categoria>(
            "dbo.sp_ObtenerCategoriaPorId",
            new { IdCategoria = idCategoria },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> CrearCategoriaAsync(Categoria categoria)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearCategoria",
            new
            {
                categoria.NombreCategoria,
                categoria.Descripcion
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> ActualizarCategoriaAsync(Categoria categoria)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_ActualizarCategoria",
            new
            {
                categoria.IdCategoria,
                categoria.NombreCategoria,
                categoria.Descripcion
            },
            commandType: CommandType.StoredProcedure
        );
    }
}