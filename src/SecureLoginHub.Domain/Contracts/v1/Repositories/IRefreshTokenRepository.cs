using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken> GetByTokenHashAsync(string tokenHash);
    Task AddAsync(RefreshToken refreshToken);
    Task UpdateAsync(RefreshToken refreshToken);
    Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(Guid userId);
    Task RevokeAllForUserAsync(Guid userId);
}
