using FluentAssertions;
using FluentValidation.TestHelper;
using SecureLoginHub.Domain.Commands.v1.CreateRole;

namespace SecureLoginHub.UnitTests.Commands;

public class CreateRoleCommandValidatorTests
{
    private readonly CreateRoleCommandValidator _validator = new();

    [Fact]
    public void ShouldHaveError_WhenNameIsEmpty()
    {
        var command = new CreateRoleCommand("", "desc");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void ShouldNotHaveError_WhenCommandIsValid()
    {
        var command = new CreateRoleCommand("admin", "Administrator role");
        var result = _validator.TestValidate(command);
        result.IsValid.Should().BeTrue();
    }
}
