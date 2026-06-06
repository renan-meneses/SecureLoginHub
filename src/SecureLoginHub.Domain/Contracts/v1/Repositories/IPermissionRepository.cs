using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IPermissionRepository
{
    Task<Permission> GetByIdAsync(Guid id);
    Task<Permission> GetByNameAsync(string name);
    Task<bool> ExistsByNameAsync(string name);
    Task AddAsync(Permission permission);
    Task<IEnumerable<Permission>> GetAllAsync();
}
