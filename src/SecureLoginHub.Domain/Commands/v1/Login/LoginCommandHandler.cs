using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ICurrentUserService _currentUserService;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
        _jwtTokenService = jwtTokenService;
        _refreshTokenService = refreshTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _currentUserService = currentUserService;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null || !_passwordHashService.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedBusinessException(Resources.v1.Message.InvalidCredentials);

        user.UpdateLastLogin();
        await _userRepository.UpdateAsync(user);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles.SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name).Distinct().ToList();

        var access = new Aggregates.Access(user.Id, user.Email, user.FullName, roles, permissions);
        var accessToken = _jwtTokenService.GenerateAccessToken(access);

        var refreshTokenValue = _refreshTokenService.GenerateRefreshToken();
        var refreshTokenHash = _refreshTokenService.HashToken(refreshTokenValue);
        var expiresAt = DateTime.UtcNow.Add(_refreshTokenService.GetExpiration());

        var refreshToken = Entities.v1.RefreshToken.Create(user.Id, refreshTokenHash, expiresAt, _currentUserService.GetUserId()?.ToString() ?? "unknown");
        await _refreshTokenRepository.AddAsync(refreshToken);

        return new LoginResponseDto(accessToken, refreshTokenValue, expiresAt, new CurrentUserDto(user.Id, user.FullName, user.Email, roles, permissions));
    }
}
