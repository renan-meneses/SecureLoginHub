using MediatR;
using SecureLoginHub.Domain.Dto.v1.Roles;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetRoles;

public record GetRolesQuery : IRequest<IEnumerable<RoleDto>>;
