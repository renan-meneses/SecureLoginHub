using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IRoleRepository
{
    Task<Role> GetByIdAsync(Guid id);
    Task<Role> GetByNameAsync(string name);
    Task<bool> ExistsByNameAsync(string name);
    Task AddAsync(Role role);
    Task<IEnumerable<Role>> GetAllAsync();
}
