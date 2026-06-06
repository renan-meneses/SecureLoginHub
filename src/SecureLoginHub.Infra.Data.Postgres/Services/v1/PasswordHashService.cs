using SecureLoginHub.Domain.Contracts.v1.Services;

namespace SecureLoginHub.Infra.Data.Postgres.Services.v1;

public class PasswordHashService : IPasswordHashService
{
    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
