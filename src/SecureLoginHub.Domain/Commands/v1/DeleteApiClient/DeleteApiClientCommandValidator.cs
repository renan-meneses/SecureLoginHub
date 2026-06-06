using FluentValidation;

namespace SecureLoginHub.Domain.Commands.v1.DeleteApiClient;

public class DeleteApiClientCommandValidator : AbstractValidator<DeleteApiClientCommand>
{
    public DeleteApiClientCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("API client ID is required");
    }
}
