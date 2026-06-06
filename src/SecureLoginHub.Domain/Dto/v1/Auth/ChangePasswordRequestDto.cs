namespace SecureLoginHub.Domain.Dto.v1.Auth;

public record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);
