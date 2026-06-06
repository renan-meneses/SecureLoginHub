namespace SecureLoginHub.Domain.Dto.v1.Auth;

public record LoginResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt, CurrentUserDto User);
