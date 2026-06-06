using FluentAssertions;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.UnitTests.Entities;

public class UserTests
{
    [Fact]
    public void Register_ShouldCreateUserWithActiveStatus()
    {
        var user = User.Register("John Doe", "john@example.com", "hashedPassword");

        user.Id.Should().NotBeEmpty();
        user.FullName.Should().Be("John Doe");
        user.Email.Should().Be("john@example.com");
        user.PasswordHash.Should().Be("hashedPassword");
        user.Status.Should().Be("active");
        user.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void ChangePassword_ShouldUpdatePasswordHash()
    {
        var user = User.Register("John Doe", "john@example.com", "oldHash");
        user.ChangePassword("newHash");

        user.PasswordHash.Should().Be("newHash");
    }

    [Fact]
    public void Activate_ShouldSetStatusToActive()
    {
        var user = User.Register("John", "john@test.com", "hash");
        user.Deactivate();
        user.Activate();

        user.Status.Should().Be("active");
    }

    [Fact]
    public void Deactivate_ShouldSetStatusToInactive()
    {
        var user = User.Register("John", "john@test.com", "hash");
        user.Deactivate();

        user.Status.Should().Be("inactive");
    }

    [Fact]
    public void UpdateLastLogin_ShouldSetLastLoginAt()
    {
        var user = User.Register("John", "john@test.com", "hash");
        user.UpdateLastLogin();

        user.LastLoginAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
