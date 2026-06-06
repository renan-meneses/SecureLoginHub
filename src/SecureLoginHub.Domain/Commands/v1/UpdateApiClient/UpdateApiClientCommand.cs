using MediatR;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClient;

public record UpdateApiClientCommand(Guid Id, string Name, string Description) : IRequest<Unit>;
