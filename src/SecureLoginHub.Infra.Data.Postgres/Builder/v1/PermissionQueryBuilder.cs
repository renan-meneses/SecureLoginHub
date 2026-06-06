using Dapper;
using SecureLoginHub.Domain.Dto.v1.Permissions;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class PermissionQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public PermissionQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<PermissionDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT id, name, description, created_at as CreatedAt, updated_at as UpdatedAt FROM permissions ORDER BY name";
        return await connection.QueryAsync<PermissionDto>(sql);
    }
}
