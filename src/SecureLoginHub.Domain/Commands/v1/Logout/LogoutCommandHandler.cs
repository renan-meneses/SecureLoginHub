using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRefreshTokenService _refreshTokenService;

    public LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, IRefreshTokenService refreshTokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _refreshTokenService.HashToken(request.RefreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash);

        if (storedToken != null && !storedToken.IsRevoked())
        {
            storedToken.Revoke();
            await _refreshTokenRepository.UpdateAsync(storedToken);
        }

        return Unit.Value;
    }
}
