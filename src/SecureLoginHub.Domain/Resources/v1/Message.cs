namespace SecureLoginHub.Domain.Resources.v1;

public static class Message
{
    public const string UserRegistered = "User registered successfully";
    public const string LoginSuccessful = "Login successful";
    public const string LogoutSuccessful = "Logout successful";
    public const string TokenRefreshed = "Token refreshed successfully";
    public const string PasswordChanged = "Password changed successfully";
    public const string UserNotFound = "User not found";
    public const string InvalidCredentials = "Invalid email or password";
    public const string EmailAlreadyExists = "Email already registered";
    public const string RoleNotFound = "Role not found";
    public const string PermissionNotFound = "Permission not found";
    public const string InvalidRefreshToken = "Invalid or expired refresh token";
    public const string RevokedRefreshToken = "Refresh token has been revoked";
    public const string ExpiredRefreshToken = "Refresh token has expired";
    public const string ApiClientNotFound = "API client not found";
    public const string InvalidAccessKey = "Invalid access key";
    public const string ApiClientInactive = "API client is inactive";
    public const string Unauthorized = "Unauthorized";
    public const string Forbidden = "Forbidden";
    public const string RoleAlreadyAssigned = "Role already assigned to user";
    public const string PermissionAlreadyAssigned = "Permission already assigned to role";
}
