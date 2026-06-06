using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.AssignPermissionToRole;

public record AssignPermissionToRoleCommand(Guid RoleId, Guid PermissionId) : IRequest<Unit>;
