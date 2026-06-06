using FluentAssertions;
using FluentValidation.TestHelper;
using SecureLoginHub.Domain.Commands.v1.Login;

namespace SecureLoginHub.UnitTests.Commands;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void ShouldHaveError_WhenEmailIsEmpty()
    {
        var command = new LoginCommand("", "password");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void ShouldHaveError_WhenPasswordIsEmpty()
    {
        var command = new LoginCommand("john@test.com", "");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void ShouldNotHaveError_WhenCommandIsValid()
    {
        var command = new LoginCommand("john@test.com", "password");
        var result = _validator.TestValidate(command);
        result.IsValid.Should().BeTrue();
    }
}
