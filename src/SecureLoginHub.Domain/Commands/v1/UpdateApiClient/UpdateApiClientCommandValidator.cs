using FluentValidation;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClient;

public class UpdateApiClientCommandValidator : AbstractValidator<UpdateApiClientCommand>
{
    public UpdateApiClientCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("API client ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters");
    }
}
