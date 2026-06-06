using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class RoleRepository : BasePostgresRepository, IRoleRepository
{
    public RoleRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task<Role> GetByIdAsync(Guid id)
    {
        return await Context.Roles
            .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Role> GetByNameAsync(string name)
    {
        return await Context.Roles.FirstOrDefaultAsync(r => r.Name == name);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await Context.Roles.AnyAsync(r => r.Name == name);
    }

    public async Task AddAsync(Role role)
    {
        await Context.Roles.AddAsync(role);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await Context.Roles
            .Include(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .OrderBy(r => r.Name)
            .ToListAsync();
    }
}
