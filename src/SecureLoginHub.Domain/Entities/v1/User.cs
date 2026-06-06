namespace SecureLoginHub.Domain.Entities.v1;

public class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    private User() { }

    public static User Register(string fullName, string email, string passwordHash)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName,
            Email = email,
            PasswordHash = passwordHash,
            Status = "active",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = "active";
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = "inactive";
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssignRole(Role role)
    {
        if (UserRoles.Any(ur => ur.RoleId == role.Id))
            throw new Exceptions.v1.DomainException($"User already has role '{role.Name}'");
        UserRoles.Add(new UserRole { UserId = Id, RoleId = role.Id });
    }
}
