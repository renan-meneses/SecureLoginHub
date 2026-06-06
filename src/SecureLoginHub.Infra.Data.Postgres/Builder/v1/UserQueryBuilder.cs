using Dapper;
using SecureLoginHub.Domain.Dto.v1.Users;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;
using System.Text;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class UserQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public UserQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT id, full_name as FullName, email, status, created_at as CreatedAt, last_login_at as LastLoginAt FROM users ORDER BY created_at DESC";
        return await connection.QueryAsync<UserDto>(sql);
    }
}
