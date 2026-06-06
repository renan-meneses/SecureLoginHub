using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClientStatus;

public record UpdateApiClientStatusCommand(Guid Id, string Status) : IRequest<Unit>;
