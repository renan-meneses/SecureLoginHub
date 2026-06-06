using Dapper;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class ApiClientQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public ApiClientQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ApiClientDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT id, name, status, description, created_at as CreatedAt FROM api_clients ORDER BY created_at DESC";
        return await connection.QueryAsync<ApiClientDto>(sql);
    }
}
