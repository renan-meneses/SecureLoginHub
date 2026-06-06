using MediatR;
using SecureLoginHub.Domain.Dto.v1.Permissions;

namespace SecureLoginHub.Domain.Commands.v1.CreatePermission;

public record CreatePermissionCommand(string Name, string Description) : IRequest<PermissionDto>;
