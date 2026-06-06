namespace SecureLoginHub.Domain.Entities.v1;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string CreatedByIp { get; private set; }
    public string? ReplacedByTokenHash { get; private set; }
    public User User { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string tokenHash, DateTime expiresAt, string createdByIp)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = createdByIp
        };
    }

    public void Revoke()
    {
        if (RevokedAt.HasValue)
            throw new Exceptions.v1.DomainException("Refresh token is already revoked");
        RevokedAt = DateTime.UtcNow;
    }

    public void MarkAsReplaced(string newTokenHash)
    {
        Revoke();
        ReplacedByTokenHash = newTokenHash;
    }

    public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;

    public bool IsRevoked() => RevokedAt.HasValue;

    public bool IsValid() => !IsExpired() && !IsRevoked();
}
