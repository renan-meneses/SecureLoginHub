using MediatR;
using SecureLoginHub.Domain.Dto.v1.Auth;

namespace SecureLoginHub.Domain.Commands.v1.RegisterUser;

public record RegisterUserCommand(string FullName, string Email, string Password) : IRequest<RegisterUserResponseDto>;
