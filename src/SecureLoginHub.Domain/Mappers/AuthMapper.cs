using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Mappers;

public static class AuthMapper
{
    public static CurrentUserDto ToCurrentUserDto(this User user, IReadOnlyList<string> roles, IReadOnlyList<string> permissions)
    {
        return new CurrentUserDto(user.Id, user.FullName, user.Email, roles, permissions);
    }

    public static RegisterUserResponseDto ToRegisterResponseDto(this User user)
    {
        return new RegisterUserResponseDto(user.Id, user.FullName, user.Email, user.CreatedAt);
    }
}
