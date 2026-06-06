using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class UserRepository : BasePostgresRepository, IUserRepository
{
    public UserRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task<User> GetByIdAsync(Guid id)
    {
        return await Context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return await Context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await Context.Users.AnyAsync(u => u.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await Context.Users.AddAsync(user);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        Context.Users.Update(user);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await Context.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }
}
