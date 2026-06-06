using MediatR;
using SecureLoginHub.Domain.Dto.v1.ApiClients;

namespace SecureLoginHub.Domain.Commands.v1.CreateApiClient;

public record CreateApiClientCommand(string Name, string Description) : IRequest<CreateApiClientResponseDto>;
