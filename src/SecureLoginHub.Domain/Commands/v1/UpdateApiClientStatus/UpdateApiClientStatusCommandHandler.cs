using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.UpdateApiClientStatus;

public class UpdateApiClientStatusCommandHandler : IRequestHandler<UpdateApiClientStatusCommand, Unit>
{
    private readonly IApiClientRepository _apiClientRepository;

    public UpdateApiClientStatusCommandHandler(IApiClientRepository apiClientRepository)
    {
        _apiClientRepository = apiClientRepository;
    }

    public async Task<Unit> Handle(UpdateApiClientStatusCommand request, CancellationToken cancellationToken)
    {
        var apiClient = await _apiClientRepository.GetByIdAsync(request.Id);
        if (apiClient == null)
            throw new NotFoundBusinessException(Resources.v1.Message.ApiClientNotFound);

        if (request.Status == Fixed.v1.ApiClientStatusType.Active)
            apiClient.Activate();
        else if (request.Status == Fixed.v1.ApiClientStatusType.Inactive)
            apiClient.Deactivate();
        else
            throw new BusinessRuleException($"Invalid status: {request.Status}");

        await _apiClientRepository.UpdateAsync(apiClient);
        return Unit.Value;
    }
}
