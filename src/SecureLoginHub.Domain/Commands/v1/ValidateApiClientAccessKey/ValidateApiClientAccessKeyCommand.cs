using MediatR;
using SecureLoginHub.Domain.Dto.v1.ApiClients;

namespace SecureLoginHub.Domain.Commands.v1.ValidateApiClientAccessKey;

public record ValidateApiClientAccessKeyCommand(string Name, string AccessKey) : IRequest<ValidateAccessKeyResponseDto>;
