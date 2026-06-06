using SecureLoginHub.Domain.Dto.v1.Permissions;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Mappers;

public static class PermissionMapper
{
    public static PermissionDto ToDto(this Permission permission)
    {
        return new PermissionDto(permission.Id, permission.Name, permission.Description, permission.CreatedAt, permission.UpdatedAt);
    }
}
