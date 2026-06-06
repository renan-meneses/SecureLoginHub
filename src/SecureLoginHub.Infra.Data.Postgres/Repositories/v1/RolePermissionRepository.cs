using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class RolePermissionRepository : BasePostgresRepository, IRolePermissionRepository
{
    public RolePermissionRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task AddAsync(RolePermission rolePermission)
    {
        await Context.RolePermissions.AddAsync(rolePermission);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<RolePermission>> GetByRoleIdAsync(Guid roleId)
    {
        return await Context.RolePermissions
            .Include(rp => rp.Permission)
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid roleId, Guid permissionId)
    {
        return await Context.RolePermissions.AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
    }
}
