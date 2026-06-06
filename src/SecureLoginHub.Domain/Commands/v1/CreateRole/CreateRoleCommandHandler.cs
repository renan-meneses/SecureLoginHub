using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Dto.v1.Roles;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.CreateRole;

public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleDto>
{
    private readonly IRoleRepository _roleRepository;

    public CreateRoleCommandHandler(IRoleRepository roleRepository)
    {
        _roleRepository = roleRepository;
    }

    public async Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (await _roleRepository.ExistsByNameAsync(request.Name))
            throw new ConflictBusinessException($"Role '{request.Name}' already exists");

        var role = Role.Create(request.Name, request.Description);
        await _roleRepository.AddAsync(role);

        return new RoleDto(role.Id, role.Name, role.Description, role.CreatedAt, role.UpdatedAt);
    }
}
