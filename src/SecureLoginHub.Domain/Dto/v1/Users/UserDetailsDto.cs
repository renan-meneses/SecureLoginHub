namespace SecureLoginHub.Domain.Dto.v1.Users;

public record UserDetailsDto(Guid Id, string FullName, string Email, string Status, DateTime CreatedAt, DateTime UpdatedAt, DateTime? LastLoginAt, IReadOnlyList<string> Roles);
