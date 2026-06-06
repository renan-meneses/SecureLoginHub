using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Dto.v1.Permissions;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.CreatePermission;

public class CreatePermissionCommandHandler : IRequestHandler<CreatePermissionCommand, PermissionDto>
{
    private readonly IPermissionRepository _permissionRepository;

    public CreatePermissionCommandHandler(IPermissionRepository permissionRepository)
    {
        _permissionRepository = permissionRepository;
    }

    public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        if (await _permissionRepository.ExistsByNameAsync(request.Name))
            throw new ConflictBusinessException($"Permission '{request.Name}' already exists");

        var permission = Permission.Create(request.Name, request.Description);
        await _permissionRepository.AddAsync(permission);

        return new PermissionDto(permission.Id, permission.Name, permission.Description, permission.CreatedAt, permission.UpdatedAt);
    }
}
