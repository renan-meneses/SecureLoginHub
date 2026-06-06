using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.ChangePassword;

public record ChangePasswordCommand(string CurrentPassword, string NewPassword) : IRequest<Unit>;
