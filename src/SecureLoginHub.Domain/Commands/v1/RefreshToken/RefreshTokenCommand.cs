using MediatR;
using SecureLoginHub.Domain.Dto.v1.Auth;

namespace SecureLoginHub.Domain.Commands.v1.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResponseDto>;
