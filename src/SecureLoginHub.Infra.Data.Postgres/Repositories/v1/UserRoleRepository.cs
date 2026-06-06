using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class UserRoleRepository : BasePostgresRepository, IUserRoleRepository
{
    public UserRoleRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task AddAsync(UserRole userRole)
    {
        await Context.UserRoles.AddAsync(userRole);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<UserRole>> GetByUserIdAsync(Guid userId)
    {
        return await Context.UserRoles
            .Include(ur => ur.Role)
            .Where(ur => ur.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid roleId)
    {
        return await Context.UserRoles.AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
    }
}
