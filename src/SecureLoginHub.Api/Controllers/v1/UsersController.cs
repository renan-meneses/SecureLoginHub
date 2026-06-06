using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginHub.Domain.Commands.v1.UpdateUserStatus;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Dto.v1.Users;
using SecureLoginHub.Infra.Data.Queries.v1.GetUserById;
using SecureLoginHub.Infra.Data.Queries.v1.GetUsers;

namespace SecureLoginHub.Api.Controllers.v1;

[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var query = new GetUsersQuery(page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<IEnumerable<UserDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetUserByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<UserDetailsDto>.Ok(result));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUserStatusRequestDto request)
    {
        var command = new UpdateUserStatusCommand(id, request.Status);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "User status updated"));
    }
}
