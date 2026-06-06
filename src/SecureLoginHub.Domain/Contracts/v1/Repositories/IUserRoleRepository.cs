namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IUserRoleRepository
{
    Task AddAsync(Entities.v1.UserRole userRole);
    Task<IEnumerable<Entities.v1.UserRole>> GetByUserIdAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid roleId);
}
