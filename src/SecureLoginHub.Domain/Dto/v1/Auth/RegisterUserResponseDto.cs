namespace SecureLoginHub.Domain.Dto.v1.Auth;

public record RegisterUserResponseDto(Guid Id, string FullName, string Email, DateTime CreatedAt);
