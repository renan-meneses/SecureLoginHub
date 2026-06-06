using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Exceptions.v1;

namespace SecureLoginHub.Domain.Commands.v1.DeleteApiClient;

public class DeleteApiClientCommandHandler : IRequestHandler<DeleteApiClientCommand, Unit>
{
    private readonly IApiClientRepository _apiClientRepository;

    public DeleteApiClientCommandHandler(IApiClientRepository apiClientRepository)
    {
        _apiClientRepository = apiClientRepository;
    }

    public async Task<Unit> Handle(DeleteApiClientCommand request, CancellationToken cancellationToken)
    {
        var apiClient = await _apiClientRepository.GetByIdAsync(request.Id);
        if (apiClient == null)
            throw new NotFoundBusinessException(Resources.v1.Message.ApiClientNotFound);

        await _apiClientRepository.DeleteAsync(apiClient);
        return Unit.Value;
    }
}
