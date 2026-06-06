using FluentAssertions;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Domain.Mappers;

namespace SecureLoginHub.UnitTests.Mappers;

public class UserMapperTests
{
    [Fact]
    public void ToDto_ShouldMapCorrectly()
    {
        var user = User.Register("John Doe", "john@test.com", "hash");

        var dto = user.ToDto();

        dto.Id.Should().Be(user.Id);
        dto.FullName.Should().Be(user.FullName);
        dto.Email.Should().Be(user.Email);
        dto.Status.Should().Be(user.Status);
        dto.CreatedAt.Should().Be(user.CreatedAt);
    }
}
