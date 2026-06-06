using SecureLoginHub.Domain.Dto.v1.Roles;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Mappers;

public static class RoleMapper
{
    public static RoleDto ToDto(this Role role)
    {
        return new RoleDto(role.Id, role.Name, role.Description, role.CreatedAt, role.UpdatedAt);
    }
}
