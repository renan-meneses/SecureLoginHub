using MediatR;
using SecureLoginHub.Domain.Dto.v1.Permissions;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetPermissions;

public record GetPermissionsQuery : IRequest<IEnumerable<PermissionDto>>;
