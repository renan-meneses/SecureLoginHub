using MediatR;
using SecureLoginHub.Domain.Dto.v1.Auth;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetCurrentUser;

public record GetCurrentUserQuery : IRequest<CurrentUserDto>;
