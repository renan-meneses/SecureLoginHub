using Dapper;
using SecureLoginHub.Domain.Dto.v1.Roles;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class RoleQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public RoleQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<RoleDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT id, name, description, created_at as CreatedAt, updated_at as UpdatedAt FROM roles ORDER BY name";
        return await connection.QueryAsync<RoleDto>(sql);
    }
}
