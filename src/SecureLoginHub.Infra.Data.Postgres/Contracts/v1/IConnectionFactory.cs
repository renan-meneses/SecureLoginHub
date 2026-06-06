using Npgsql;
using System.Data;

namespace SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

public interface IConnectionFactory
{
    IDbConnection CreateConnection();
}
