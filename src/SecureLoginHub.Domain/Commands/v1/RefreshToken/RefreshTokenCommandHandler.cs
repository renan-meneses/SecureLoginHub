using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponseDto>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUserRepository _userRepository;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IRefreshTokenService refreshTokenService,
        IJwtTokenService jwtTokenService,
        IUserRepository userRepository)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
        _jwtTokenService = jwtTokenService;
        _userRepository = userRepository;
    }

    public async Task<RefreshTokenResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _refreshTokenService.HashToken(request.RefreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

        if (storedToken == null)
            throw new UnauthorizedBusinessException(Resources.v1.Message.InvalidRefreshToken);

        if (storedToken.IsRevoked())
            throw new UnauthorizedBusinessException(Resources.v1.Message.RevokedRefreshToken);

        if (storedToken.IsExpired())
            throw new UnauthorizedBusinessException(Resources.v1.Message.ExpiredRefreshToken);

        var user = await _userRepository.GetByIdAsync(storedToken.UserId);
        if (user == null)
            throw new NotFoundBusinessException(Resources.v1.Message.UserNotFound);

        var newRefreshTokenValue = _refreshTokenService.GenerateRefreshToken();
        var newRefreshTokenHash = _refreshTokenService.HashToken(newRefreshTokenValue);
        var expiresAt = DateTime.UtcNow.Add(_refreshTokenService.GetExpiration());

        storedToken.MarkAsReplaced(newRefreshTokenHash);
        await _refreshTokenRepository.UpdateAsync(storedToken);

        var newRefreshToken = Entities.v1.RefreshToken.Create(user.Id, newRefreshTokenHash, expiresAt, "refresh");
        await _refreshTokenRepository.AddAsync(newRefreshToken);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles.SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name).Distinct().ToList();

        var access = new Aggregates.Access(user.Id, user.Email, user.FullName, roles, permissions);
        var newAccessToken = _jwtTokenService.GenerateAccessToken(access);

        return new RefreshTokenResponseDto(newAccessToken, newRefreshTokenValue, expiresAt);
    }
}
