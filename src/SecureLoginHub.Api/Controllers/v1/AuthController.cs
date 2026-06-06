using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecureLoginHub.Domain.Commands.v1.ChangePassword;
using SecureLoginHub.Domain.Commands.v1.Login;
using SecureLoginHub.Domain.Commands.v1.Logout;
using SecureLoginHub.Domain.Commands.v1.RefreshToken;
using SecureLoginHub.Domain.Commands.v1.RegisterUser;
using SecureLoginHub.Domain.Dto.v1;
using SecureLoginHub.Domain.Dto.v1.Auth;
using SecureLoginHub.Infra.Data.Queries.v1.GetCurrentUser;

namespace SecureLoginHub.Api.Controllers.v1;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequestDto request)
    {
        var command = new RegisterUserCommand(request.FullName, request.Email, request.Password);
        var result = await _mediator.Send(command);
        return Created(string.Empty, ApiResponse<RegisterUserResponseDto>.Ok(result, Domain.Resources.v1.Message.UserRegistered));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await _mediator.Send(command);
        return Ok(ApiResponse<LoginResponseDto>.Ok(result, Domain.Resources.v1.Message.LoginSuccessful));
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        var command = new RefreshTokenCommand(request.RefreshToken);
        var result = await _mediator.Send(command);
        return Ok(ApiResponse<RefreshTokenResponseDto>.Ok(result, Domain.Resources.v1.Message.TokenRefreshed));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request)
    {
        var command = new LogoutCommand(request.RefreshToken);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, Domain.Resources.v1.Message.LogoutSuccessful));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var query = new GetCurrentUserQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResponse<CurrentUserDto>.Ok(result));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
    {
        var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword);
        await _mediator.Send(command);
        return Ok(ApiResponse<string>.Ok(null, Domain.Resources.v1.Message.PasswordChanged));
    }
}
