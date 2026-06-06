using MediatR;
using SecureLoginHub.Domain.Dto.v1.Users;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDetailsDto>;
