using System.Data;

namespace ExpedienT.Data.Connection;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
