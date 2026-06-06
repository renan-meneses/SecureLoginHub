using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetCurrentUserQueryHandler(IUserRepository userRepository, ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId()
            ?? throw new UnauthorizedBusinessException(Domain.Resources.v1.Message.Unauthorized);

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new NotFoundBusinessException(Domain.Resources.v1.Message.UserNotFound);

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var permissions = user.UserRoles.SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name).Distinct().ToList();

        return new CurrentUserDto(user.Id, user.FullName, user.Email, roles, permissions);
    }
}
