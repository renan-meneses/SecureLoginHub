using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class PermissionRepository : BasePostgresRepository, IPermissionRepository
{
    public PermissionRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task<Permission> GetByIdAsync(Guid id)
    {
        return await Context.Permissions.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Permission> GetByNameAsync(string name)
    {
        return await Context.Permissions.FirstOrDefaultAsync(p => p.Name == name);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await Context.Permissions.AnyAsync(p => p.Name == name);
    }

    public async Task AddAsync(Permission permission)
    {
        await Context.Permissions.AddAsync(permission);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<Permission>> GetAllAsync()
    {
        return await Context.Permissions.OrderBy(p => p.Name).ToListAsync();
    }
}
