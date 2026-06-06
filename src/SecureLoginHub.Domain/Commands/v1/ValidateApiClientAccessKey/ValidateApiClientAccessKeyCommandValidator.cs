using FluentValidation;

namespace SecureLoginHub.Domain.Commands.v1.ValidateApiClientAccessKey;

public class ValidateApiClientAccessKeyCommandValidator : AbstractValidator<ValidateApiClientAccessKeyCommand>
{
    public ValidateApiClientAccessKeyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("API client name is required");

        RuleFor(x => x.AccessKey)
            .NotEmpty().WithMessage("Access key is required");
    }
}
