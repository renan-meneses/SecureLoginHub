namespace SecureLoginHub.Domain.Dto.v1.Auth;

public record CurrentUserDto(Guid Id, string FullName, string Email, IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions);
