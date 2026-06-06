using Npgsql;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;
using System.Data;

namespace SecureLoginHub.Infra.Data.Postgres.Factory.v1;

public class ConnectionFactory : IConnectionFactory
{
    private readonly string _connectionString;

    public ConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}
