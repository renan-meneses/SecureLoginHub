using MediatR;
using SecureLoginHub.Domain.Dto.v1.Users;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetUsers;

public record GetUsersQuery(int Page = 1, int PageSize = 20) : IRequest<IEnumerable<UserDto>>;
