using FluentAssertions;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.UnitTests.Entities;

public class RefreshTokenTests
{
    [Fact]
    public void Create_ShouldSetProperties()
    {
        var expiresAt = DateTime.UtcNow.AddDays(7);
        var token = RefreshToken.Create(Guid.NewGuid(), "tokenHash", expiresAt, "127.0.0.1");

        token.Id.Should().NotBeEmpty();
        token.TokenHash.Should().Be("tokenHash");
        token.ExpiresAt.Should().Be(expiresAt);
        token.CreatedByIp.Should().Be("127.0.0.1");
        token.RevokedAt.Should().BeNull();
        token.ReplacedByTokenHash.Should().BeNull();
    }

    [Fact]
    public void Revoke_ShouldSetRevokedAt()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "hash", DateTime.UtcNow.AddDays(1), "ip");
        token.Revoke();

        token.RevokedAt.Should().NotBeNull();
        token.IsRevoked().Should().BeTrue();
    }

    [Fact]
    public void IsValid_ShouldReturnTrue_WhenNotExpiredAndNotRevoked()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "hash", DateTime.UtcNow.AddDays(1), "ip");
        token.IsValid().Should().BeTrue();
    }

    [Fact]
    public void IsValid_ShouldReturnFalse_WhenExpired()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "hash", DateTime.UtcNow.AddDays(-1), "ip");
        token.IsValid().Should().BeFalse();
        token.IsExpired().Should().BeTrue();
    }

    [Fact]
    public void IsValid_ShouldReturnFalse_WhenRevoked()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "hash", DateTime.UtcNow.AddDays(1), "ip");
        token.Revoke();
        token.IsValid().Should().BeFalse();
    }

    [Fact]
    public void MarkAsReplaced_ShouldRevokeAndSetReplacement()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), "oldHash", DateTime.UtcNow.AddDays(1), "ip");
        token.MarkAsReplaced("newHash");

        token.IsRevoked().Should().BeTrue();
        token.ReplacedByTokenHash.Should().Be("newHash");
    }
}
