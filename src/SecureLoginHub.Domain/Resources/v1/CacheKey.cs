namespace SecureLoginHub.Domain.Resources.v1;

public static class CacheKey
{
    public static string UserById(Guid id) => $"user:{id}";
    public static string UserByEmail(string email) => $"user:email:{email}";
    public static string RoleById(Guid id) => $"role:{id}";
    public static string PermissionById(Guid id) => $"permission:{id}";
    public static string ApiClientById(Guid id) => $"api-client:{id}";
    public static string UserPermissions(Guid userId) => $"user:{userId}:permissions";
    public static string AllRoles() => "roles:all";
    public static string AllPermissions() => "permissions:all";
}
