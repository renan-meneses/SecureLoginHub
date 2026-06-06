using SecureLoginHub.Domain.Dto.v1.Users;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Mappers;

public static class UserMapper
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(user.Id, user.FullName, user.Email, user.Status, user.CreatedAt, user.LastLoginAt);
    }

    public static UserDetailsDto ToDetailsDto(this User user)
    {
        var roles = user.UserRoles?.Select(ur => ur.Role?.Name).Where(r => r != null).ToList() ?? new List<string>();
        return new UserDetailsDto(user.Id, user.FullName, user.Email, user.Status, user.CreatedAt, user.UpdatedAt, user.LastLoginAt, roles);
    }
}
