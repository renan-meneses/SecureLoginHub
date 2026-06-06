namespace SecureLoginHub.Domain.Aggregates;

public class Access
{
    public Guid UserId { get; }
    public string Email { get; }
    public string FullName { get; }
    public IReadOnlyList<string> Roles { get; }
    public IReadOnlyList<string> Permissions { get; }

    public Access(Guid userId, string email, string fullName, IReadOnlyList<string> roles, IReadOnlyList<string> permissions)
    {
        UserId = userId;
        Email = email;
        FullName = fullName;
        Roles = roles;
        Permissions = permissions;
    }
}
