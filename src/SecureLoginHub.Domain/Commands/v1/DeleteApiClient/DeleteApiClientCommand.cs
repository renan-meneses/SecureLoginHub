using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.DeleteApiClient;

public record DeleteApiClientCommand(Guid Id) : IRequest<Unit>;
