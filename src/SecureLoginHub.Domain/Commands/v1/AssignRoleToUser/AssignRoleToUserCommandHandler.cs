using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.AssignRoleToUser;

public class AssignRoleToUserCommandHandler : IRequestHandler<AssignRoleToUserCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRoleRepository _userRoleRepository;

    public AssignRoleToUserCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUserRoleRepository userRoleRepository)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
    }

    public async Task<Unit> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
            throw new NotFoundBusinessException(Resources.v1.Message.UserNotFound);

        var role = await _roleRepository.GetByIdAsync(request.RoleId);
        if (role == null)
            throw new NotFoundBusinessException(Resources.v1.Message.RoleNotFound);

        if (await _userRoleRepository.ExistsAsync(request.UserId, request.RoleId))
            throw new ConflictBusinessException(Resources.v1.Message.RoleAlreadyAssigned);

        user.AssignRole(role);
        await _userRoleRepository.AddAsync(new Entities.v1.UserRole { UserId = request.UserId, RoleId = request.RoleId });

        return Unit.Value;
    }
}
