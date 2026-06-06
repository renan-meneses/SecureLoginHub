using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginHub.Domain.Commands.v1.CreateApiClient;
using SecureLoginHub.Domain.Commands.v1.DeleteApiClient;
using SecureLoginHub.Domain.Commands.v1.UpdateApiClient;
using SecureLoginHub.Domain.Commands.v1.UpdateApiClientStatus;
using SecureLoginHub.Domain.Commands.v1.ValidateApiClientAccessKey;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Infra.Data.Queries.v1.GetApiClientById;
using SecureLoginHub.Infra.Data.Queries.v1.GetApiClients;

namespace SecureLoginHub.Api.Controllers.v1;

[ApiController]
[Route("api/v1/api-clients")]
[Authorize]
public class ApiClientsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApiClientsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetApiClientsQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<IEnumerable<ApiClientDto>>.Ok(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetApiClientByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<ApiClientDetailsDto>.Ok(result));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateApiClientRequestDto request)
    {
        var command = new CreateApiClientCommand(request.Name, request.Description);
        var result = await _mediator.Send(command);
        return Created(string.Empty, ApiResponse<CreateApiClientResponseDto>.Ok(result, "API client created successfully"));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateApiClientRequestDto request)
    {
        var command = new UpdateApiClientCommand(id, request.Name, request.Description);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "API client updated successfully"));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateApiClientStatusRequestDto request)
    {
        var command = new UpdateApiClientStatusCommand(id, request.Status);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "API client status updated"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteApiClientCommand(id);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, "API client deleted successfully"));
    }

    [HttpPost("validate-access-key")]
    [AllowAnonymous]
    public async Task<IActionResult> ValidateAccessKey([FromBody] ValidateAccessKeyRequestDto request)
    {
        var command = new ValidateApiClientAccessKeyCommand(request.Name, request.AccessKey);
        var result = await _mediator.Send(command);
        return Ok(ApiResponse<ValidateAccessKeyResponseDto>.Ok(result));
    }
}
