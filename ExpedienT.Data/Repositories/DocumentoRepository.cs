using Dapper;
using ExpedienT.Core.Entities;
using ExpedienT.Core.Interfaces;
using ExpedienT.Data.Connection;
using System.Data;

namespace ExpedienT.Data.Repositories;

public class DocumentoRepository : IDocumentoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DocumentoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Documento>> ObtenerDocumentosPorExpedienteAsync(int idExpediente)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryAsync<Documento>(
            "dbo.sp_ObtenerDocumentosPorExpediente",
            new { IdExpediente = idExpediente },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<Documento?> ObtenerDocumentoPorIdAsync(int idDocumento)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<Documento>(
            "dbo.sp_ObtenerDocumentoPorId",
            new { IdDocumento = idDocumento },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<int> CrearDocumentoAsync(Documento documento)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<int>(
            "dbo.sp_CrearDocumento",
            new
            {
                documento.IdExpediente,
                documento.IdCategoria,
                documento.NombreArchivo,
                documento.TipoArchivo,
                documento.RutaArchivo,
                documento.TamanoBytes,
                documento.Descripcion,
                documento.FechaVencimiento,
                documento.IdUsuario
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> ActualizarDocumentoAsync(Documento documento)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_ActualizarDocumento",
            new
            {
                documento.IdDocumento,
                documento.IdCategoria,
                documento.NombreArchivo,
                documento.Descripcion,
                documento.FechaVencimiento
            },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<bool> EliminarDocumentoAsync(int idDocumento)
    {
        using var connection = _connectionFactory.CreateConnection();

        return await connection.QuerySingleAsync<bool>(
            "dbo.sp_EliminarDocumento",
            new { IdDocumento = idDocumento },
            commandType: CommandType.StoredProcedure
        );
    }
}
