using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.AssignRoleToUser;

public record AssignRoleToUserCommand(Guid UserId, Guid RoleId) : IRequest<Unit>;
