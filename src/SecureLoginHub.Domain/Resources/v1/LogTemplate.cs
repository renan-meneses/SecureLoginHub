namespace SecureLoginHub.Domain.Resources.v1;

public static class LogTemplate
{
    public const string CommandExecuted = "Command {CommandName} executed by user {UserId}";
    public const string QueryExecuted = "Query {QueryName} executed by user {UserId}";
    public const string UserAuthenticated = "User {UserId} authenticated successfully";
    public const string TokenRefreshed = "Token refreshed for user {UserId}";
    public const string PasswordChangedEvent = "Password changed for user {UserId}";
    public const string ApiClientValidated = "API client {ApiClientId} access key validated";
}
