using FluentAssertions;
using FluentValidation.TestHelper;
using SecureLoginHub.Domain.Commands.v1.RegisterUser;

namespace SecureLoginHub.UnitTests.Commands;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public void ShouldHaveError_WhenEmailIsEmpty()
    {
        var command = new RegisterUserCommand("John", "", "Password123!");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void ShouldHaveError_WhenEmailIsInvalid()
    {
        var command = new RegisterUserCommand("John", "invalid-email", "Password123!");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void ShouldHaveError_WhenPasswordIsTooShort()
    {
        var command = new RegisterUserCommand("John", "john@test.com", "Short1!");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void ShouldNotHaveError_WhenCommandIsValid()
    {
        var command = new RegisterUserCommand("John Doe", "john@test.com", "ValidPass123!");
        var result = _validator.TestValidate(command);
        result.IsValid.Should().BeTrue();
    }
}
