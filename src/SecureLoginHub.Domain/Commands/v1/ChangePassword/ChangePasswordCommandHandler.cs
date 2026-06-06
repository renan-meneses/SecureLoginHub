using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.ChangePassword;

public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;
    private readonly ICurrentUserService _currentUserService;

    public ChangePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
        _currentUserService = currentUserService;
    }

    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId()
            ?? throw new UnauthorizedBusinessException(Resources.v1.Message.Unauthorized);

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundBusinessException(Resources.v1.Message.UserNotFound);

        if (!_passwordHashService.Verify(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedBusinessException(Resources.v1.Message.InvalidCredentials);

        var newPasswordHash = _passwordHashService.Hash(request.NewPassword);
        user.ChangePassword(newPasswordHash);
        await _userRepository.UpdateAsync(user);

        return Unit.Value;
    }
}
