using FluentAssertions;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.UnitTests.Entities;

public class ApiClientTests
{
    [Fact]
    public void Create_ShouldSetProperties()
    {
        var client = ApiClient.Create("MyApp", "keyHash", "Test client");

        client.Id.Should().NotBeEmpty();
        client.Name.Should().Be("MyApp");
        client.AccessKeyHash.Should().Be("keyHash");
        client.Status.Should().Be("active");
        client.Description.Should().Be("Test client");
    }

    [Fact]
    public void Activate_ShouldSetStatusActive()
    {
        var client = ApiClient.Create("App", "hash", "desc");
        client.Deactivate();
        client.Activate();

        client.IsActive().Should().BeTrue();
        client.Status.Should().Be("active");
    }

    [Fact]
    public void Deactivate_ShouldSetStatusInactive()
    {
        var client = ApiClient.Create("App", "hash", "desc");
        client.Deactivate();

        client.IsActive().Should().BeFalse();
        client.Status.Should().Be("inactive");
    }

    [Fact]
    public void ChangeAccessKeyHash_ShouldUpdateHash()
    {
        var client = ApiClient.Create("App", "oldHash", "desc");
        client.ChangeAccessKeyHash("newHash");

        client.AccessKeyHash.Should().Be("newHash");
    }
}
