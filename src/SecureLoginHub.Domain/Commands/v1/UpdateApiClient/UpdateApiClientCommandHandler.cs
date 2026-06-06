using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClient;

public class UpdateApiClientCommandHandler : IRequestHandler<UpdateApiClientCommand, Unit>
{
    private readonly IApiClientRepository _apiClientRepository;

    public UpdateApiClientCommandHandler(IApiClientRepository apiClientRepository)
    {
        _apiClientRepository = apiClientRepository;
    }

    public async Task<Unit> Handle(UpdateApiClientCommand request, CancellationToken cancellationToken)
    {
        var apiClient = await _apiClientRepository.GetByIdAsync(request.Id);
        if (apiClient == null)
            throw new NotFoundBusinessException(Resources.v1.Message.ApiClientNotFound);

        if (apiClient.Name != request.Name && await _apiClientRepository.ExistsByNameAsync(request.Name))
            throw new ConflictBusinessException($"API client name '{request.Name}' already exists");

        apiClient.GetType().GetProperty("Name").SetValue(apiClient, request.Name);
        apiClient.GetType().GetProperty("Description").SetValue(apiClient, request.Description);
        apiClient.GetType().GetProperty("UpdatedAt").SetValue(apiClient, DateTime.UtcNow);

        await _apiClientRepository.UpdateAsync(apiClient);
        return Unit.Value;
    }
}
