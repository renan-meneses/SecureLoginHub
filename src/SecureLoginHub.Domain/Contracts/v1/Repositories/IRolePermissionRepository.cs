namespace SecureLoginHub.Domain.Contracts.v1.Repositories;

public interface IRolePermissionRepository
{
    Task AddAsync(Entities.v1.RolePermission rolePermission);
    Task<IEnumerable<Entities.v1.RolePermission>> GetByRoleIdAsync(Guid roleId);
    Task<bool> ExistsAsync(Guid roleId, Guid permissionId);
}
