using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.AssignPermissionToRole;

public class AssignPermissionToRoleCommandHandler : IRequestHandler<AssignPermissionToRoleCommand, Unit>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;

    public AssignPermissionToRoleCommandHandler(
        IRoleRepository roleRepository,
        IPermissionRepository permissionRepository,
        IRolePermissionRepository rolePermissionRepository)
    {
        _roleRepository = roleRepository;
        _permissionRepository = permissionRepository;
        _rolePermissionRepository = rolePermissionRepository;
    }

    public async Task<Unit> Handle(AssignPermissionToRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _roleRepository.GetByIdAsync(request.RoleId);
        if (role == null)
            throw new NotFoundBusinessException(Resources.v1.Message.RoleNotFound);

        var permission = await _permissionRepository.GetByIdAsync(request.PermissionId);
        if (permission == null)
            throw new NotFoundBusinessException(Resources.v1.Message.PermissionNotFound);

        if (await _rolePermissionRepository.ExistsAsync(request.RoleId, request.PermissionId))
            throw new ConflictBusinessException(Resources.v1.Message.PermissionAlreadyAssigned);

        await _rolePermissionRepository.AddAsync(new Entities.v1.RolePermission { RoleId = request.RoleId, PermissionId = request.PermissionId });

        return Unit.Value;
    }
}
