namespace SecureLoginHub.Domain.Resources.v1;

public static class SecurityPolicy
{
    public const string AdminOnly = "AdminOnly";
    public const string UserOrAdmin = "UserOrAdmin";
    public const string ManageUsers = "ManageUsers";
    public const string ManageRoles = "ManageRoles";
    public const string ManagePermissions = "ManagePermissions";
    public const string ManageApiClients = "ManageApiClients";
}
