using FluentValidation;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClientStatus;

public class UpdateApiClientStatusCommandValidator : AbstractValidator<UpdateApiClientStatusCommand>
{
    public UpdateApiClientStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("API client ID is required");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(s => s == "active" || s == "inactive").WithMessage("Status must be 'active' or 'inactive'");
    }
}
