namespace SecureLoginHub.Domain.Entities.v1;

public class ApiClient
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string AccessKeyHash { get; private set; }
    public string Status { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private ApiClient() { }

    public static ApiClient Create(string name, string accessKeyHash, string description)
    {
        return new ApiClient
        {
            Id = Guid.NewGuid(),
            Name = name,
            AccessKeyHash = accessKeyHash,
            Status = "active",
            Description = description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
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

    public bool IsActive() => Status == "active";

    public void ChangeAccessKeyHash(string newAccessKeyHash)
    {
        AccessKeyHash = newAccessKeyHash;
        UpdatedAt = DateTime.UtcNow;
    }
}
