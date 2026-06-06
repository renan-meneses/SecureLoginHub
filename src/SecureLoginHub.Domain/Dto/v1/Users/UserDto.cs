namespace SecureLoginHub.Domain.Dto.v1.Users;

public record UserDto(Guid Id, string FullName, string Email, string Status, DateTime CreatedAt, DateTime? LastLoginAt);
