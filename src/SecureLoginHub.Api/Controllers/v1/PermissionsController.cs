using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginHub.Domain.Commands.v1.AssignPermissionToRole;
using SecureLoginHub.Domain.Commands.v1.CreatePermission;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Dto.v1.Permissions;
using SecureLoginHub.Infra.Data.Queries.v1.GetPermissions;

namespace SecureLoginHub.Api.Controllers.v1;

[ApiController]
[Route("api/v1/permissions")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetPermissionsQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<IEnumerable<PermissionDto>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePermissionRequestDto request)
    {
        var command = new CreatePermissionCommand(request.Name, request.Description);
        var result = await _mediator.Send(command);
        return Created(string.Empty, ApiResponse<PermissionDto>.Ok(result, "Permission created successfully"));
    }

    [HttpPost("roles/{roleId:guid}/permissions")]
    public async Task<IActionResult> AssignToRole(Guid roleId, [FromBody] AssignPermissionToRoleRequestDto request)
    {
        var command = new AssignPermissionToRoleCommand(roleId, request.PermissionId);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "Permission assigned to role successfully"));
    }
}
