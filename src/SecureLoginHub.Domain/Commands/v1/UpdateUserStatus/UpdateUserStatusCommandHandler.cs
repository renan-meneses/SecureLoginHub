using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.UpdateUserStatus;

public class UpdateUserStatusCommandHandler : IRequestHandler<UpdateUserStatusCommand, Unit>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserStatusCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(UpdateUserStatusCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
            throw new NotFoundBusinessException(Resources.v1.Message.UserNotFound);

        if (request.Status == Fixed.v1.UserStatusType.Active)
            user.Activate();
        else if (request.Status == Fixed.v1.UserStatusType.Inactive)
            user.Deactivate();
        else
            throw new BusinessRuleException($"Invalid status: {request.Status}");

        await _userRepository.UpdateAsync(user);
        return Unit.Value;
    }
}
