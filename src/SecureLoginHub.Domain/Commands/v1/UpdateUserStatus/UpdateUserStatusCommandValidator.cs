using FluentValidation;

namespace SecureLoginHub.Domain.Commands.v1.UpdateUserStatus;

public class UpdateUserStatusCommandValidator : AbstractValidator<UpdateUserStatusCommand>
{
    public UpdateUserStatusCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(s => s == "active" || s == "inactive").WithMessage("Status must be 'active' or 'inactive'");
    }
}
