using MediatR;
using SecureLoginHub.Domain.Dto.v1.Roles;

namespace SecureLoginHub.Domain.Commands.v1.CreateRole;

public record CreateRoleCommand(string Name, string Description) : IRequest<RoleDto>;
