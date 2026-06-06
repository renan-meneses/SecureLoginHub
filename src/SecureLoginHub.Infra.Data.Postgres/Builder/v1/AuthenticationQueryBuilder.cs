using Dapper;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class AuthenticationQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public AuthenticationQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<bool> IsEmailRegisteredAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT COUNT(1) FROM users WHERE email = @email";
        return await connection.ExecuteScalarAsync<int>(sql, new { email }) > 0;
    }
}
