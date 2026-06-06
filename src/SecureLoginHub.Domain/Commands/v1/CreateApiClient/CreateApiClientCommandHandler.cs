using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Domain.Entities.v1;
using SecureLoginHub.Domain.Exceptions.v1;
using SecureLoginHub.Domain.Helpers.v1;

namespace SecureLoginHub.Domain.Commands.v1.CreateApiClient;

public class CreateApiClientCommandHandler : IRequestHandler<CreateApiClientCommand, CreateApiClientResponseDto>
{
    private readonly IApiClientRepository _apiClientRepository;
    private readonly IAccessKeyHashService _accessKeyHashService;

    public CreateApiClientCommandHandler(IApiClientRepository apiClientRepository, IAccessKeyHashService accessKeyHashService)
    {
        _apiClientRepository = apiClientRepository;
        _accessKeyHashService = accessKeyHashService;
    }

    public async Task<CreateApiClientResponseDto> Handle(CreateApiClientCommand request, CancellationToken cancellationToken)
    {
        if (await _apiClientRepository.ExistsByNameAsync(request.Name))
            throw new ConflictBusinessException($"API client '{request.Name}' already exists");

        var rawAccessKey = TokenHelper.GenerateSecureToken(32);
        var accessKeyHash = _accessKeyHashService.Hash(rawAccessKey);
        var apiClient = ApiClient.Create(request.Name, accessKeyHash, request.Description);
        await _apiClientRepository.AddAsync(apiClient);

        return new CreateApiClientResponseDto(apiClient.Id, apiClient.Name, rawAccessKey, apiClient.Status, apiClient.CreatedAt);
    }
}
