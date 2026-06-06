using FluentAssertions;
using SecureLoginHub.Domain.Helpers.v1;

namespace SecureLoginHub.UnitTests.Helpers;

public class TokenHelperTests
{
    [Fact]
    public void GenerateSecureToken_ShouldReturnBase64String()
    {
        var token = TokenHelper.GenerateSecureToken();
        token.Should().NotBeNullOrEmpty();
        Convert.FromBase64String(token);
    }

    [Fact]
    public void GenerateSecureToken_ShouldBeUnique()
    {
        var token1 = TokenHelper.GenerateSecureToken();
        var token2 = TokenHelper.GenerateSecureToken();
        token1.Should().NotBe(token2);
    }
}
