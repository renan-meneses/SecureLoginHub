using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IApiClientRepository
{
    Task<ApiClient> GetByIdAsync(Guid id);
    Task<ApiClient> GetByNameAsync(string name);
    Task<bool> ExistsByNameAsync(string name);
    Task AddAsync(ApiClient apiClient);
    Task UpdateAsync(ApiClient apiClient);
    Task DeleteAsync(ApiClient apiClient);
    Task<IEnumerable<ApiClient>> GetAllAsync();
}
