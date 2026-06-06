using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public RegisterUserCommandHandler(IUserRepository userRepository, IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<RegisterUserResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email))
            throw new ConflictBusinessException(Resources.v1.Message.EmailAlreadyExists);

        var passwordHash = _passwordHashService.Hash(request.Password);
        var user = User.Register(request.FullName, request.Email, passwordHash);
        await _userRepository.AddAsync(user);

        return new RegisterUserResponseDto(user.Id, user.FullName, user.Email, user.CreatedAt);
    }
}
