using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginHub.Domain.Commands.v1.AssignRoleToUser;
using SecureLoginHub.Domain.Commands.v1.CreateRole;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Dto.v1.Roles;
using SecureLoginHub.Infra.Data.Queries.v1.GetRoles;

namespace SecureLoginHub.Api.Controllers.v1;

[ApiController]
[Route("api/v1/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetRolesQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<IEnumerable<RoleDto>>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequestDto request)
    {
        var command = new CreateRoleCommand(request.Name, request.Description);
        var result = await _mediator.Send(command);
        return Created(string.Empty, ApiResponse<RoleDto>.Ok(result, "Role created successfully"));
    }

    [HttpPost("users/{userId:guid}/roles")]
    public async Task<IActionResult> AssignToUser(Guid userId, [FromBody] AssignRoleToUserRequestDto request)
    {
        var command = new AssignRoleToUserCommand(userId, request.RoleId);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "Role assigned successfully"));
    }
}
