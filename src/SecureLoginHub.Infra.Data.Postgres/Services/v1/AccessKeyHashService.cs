using SecureLoginHub.Domain.Contracts.v1.Services;

namespace SecureLoginHub.Infra.Data.Postgres.Services.v1;

public class AccessKeyHashService : IAccessKeyHashService
{
    public string Hash(string accessKey)
    {
        return BCrypt.Net.BCrypt.HashPassword(accessKey);
    }

    public bool Verify(string accessKey, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(accessKey, hash);
    }
}
