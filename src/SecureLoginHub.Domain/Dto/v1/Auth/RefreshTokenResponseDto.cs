namespace SecureLoginHub.Domain.Dto.v1.Auth;

public record RefreshTokenResponseDto(string AccessToken, string RefreshToken, DateTime ExpiresAt);
