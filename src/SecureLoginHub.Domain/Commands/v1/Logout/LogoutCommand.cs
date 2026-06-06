using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.Logout;

public record LogoutCommand(string RefreshToken) : IRequest<Unit>;
