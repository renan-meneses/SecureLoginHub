using MediatR;
using SecureLoginHub.Domain.Dto.v1.Auth;

namespace SecureLoginHub.Domain.Commands.v1.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponseDto>;
