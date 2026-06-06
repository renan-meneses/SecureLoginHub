using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Helpers.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Services.v1;

public class RefreshTokenService : IRefreshTokenService
{
    private readonly TimeSpan _expiration = TimeSpan.FromDays(7);

    public string GenerateRefreshToken()
    {
        return TokenHelper.GenerateSecureToken(64);
    }

    public string HashToken(string token)
    {
        return HashHelper.Sha256(token);
    }

    public TimeSpan GetExpiration()
    {
        return _expiration;
    }
}
