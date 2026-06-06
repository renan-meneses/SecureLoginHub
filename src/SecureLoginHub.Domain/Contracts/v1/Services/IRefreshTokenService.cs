namespace SecureLoginHub.Domain.Contracts.v1.Services;

public interface IRefreshTokenService
{
    string GenerateRefreshToken();
    string HashToken(string token);
    TimeSpan GetExpiration();
}
