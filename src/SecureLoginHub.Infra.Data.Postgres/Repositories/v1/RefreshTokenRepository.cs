using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class RefreshTokenRepository : BasePostgresRepository, IRefreshTokenRepository
{
    public RefreshTokenRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task<RefreshToken> GetByTokenHashAsync(string tokenHash)
    {
        return await Context.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash);
    }

    public async Task AddAsync(RefreshToken refreshToken)
    {
        await Context.RefreshTokens.AddAsync(refreshToken);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(RefreshToken refreshToken)
    {
        Context.RefreshTokens.Update(refreshToken);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(Guid userId)
    {
        return await Context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null && rt.ExpiresAt > DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task RevokeAllForUserAsync(Guid userId)
    {
        var tokens = await Context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.RevokedAt == null)
            .ToListAsync();

        foreach (var token in tokens)
        {
            try { token.Revoke(); } catch { }
        }

        await SaveChangesAsync();
    }
}
