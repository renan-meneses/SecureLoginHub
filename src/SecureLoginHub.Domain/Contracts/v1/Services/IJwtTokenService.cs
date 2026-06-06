using SecureLoginHub.Domain.Aggregates;

namespace SecureLoginHub.Domain.Contracts.v1.Services;

public interface IJwtTokenService
{
    string GenerateAccessToken(Access access);
}
