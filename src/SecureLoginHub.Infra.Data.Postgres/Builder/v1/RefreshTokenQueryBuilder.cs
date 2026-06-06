using Dapper;
using SecureLoginHub.Infra.Data.Postgres.Contracts.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Builder.v1;

public class RefreshTokenQueryBuilder
{
    private readonly IConnectionFactory _connectionFactory;

    public RefreshTokenQueryBuilder(IConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task RevokeAllForUserAsync(Guid userId)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "UPDATE refresh_tokens SET revoked_at = @now WHERE user_id = @userId AND revoked_at IS NULL";
        await connection.ExecuteAsync(sql, new { userId, now = DateTime.UtcNow });
    }
}
