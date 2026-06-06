using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.UpdateUserStatus;

public record UpdateUserStatusCommand(Guid UserId, string Status) : IRequest<Unit>;
