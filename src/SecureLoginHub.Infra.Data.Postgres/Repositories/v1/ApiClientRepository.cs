using Microsoft.EntityFrameworkCore;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Infra.Data.Postgres.Context.v1;

namespace SecureLoginHub.Infra.Data.Postgres.Repositories.v1;

public class ApiClientRepository : BasePostgresRepository, IApiClientRepository
{
    public ApiClientRepository(SecureLoginHubDbContext context) : base(context) { }

    public async Task<ApiClient> GetByIdAsync(Guid id)
    {
        return await Context.ApiClients.FirstOrDefaultAsync(ac => ac.Id == id);
    }

    public async Task<ApiClient> GetByNameAsync(string name)
    {
        return await Context.ApiClients.FirstOrDefaultAsync(ac => ac.Name == name);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await Context.ApiClients.AnyAsync(ac => ac.Name == name);
    }

    public async Task AddAsync(ApiClient apiClient)
    {
        await Context.ApiClients.AddAsync(apiClient);
        await SaveChangesAsync();
    }

    public async Task UpdateAsync(ApiClient apiClient)
    {
        Context.ApiClients.Update(apiClient);
        await SaveChangesAsync();
    }

    public async Task DeleteAsync(ApiClient apiClient)
    {
        Context.ApiClients.Remove(apiClient);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<ApiClient>> GetAllAsync()
    {
        return await Context.ApiClients.OrderByDescending(ac => ac.CreatedAt).ToListAsync();
    }
}
