using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Domain.Exceptions.v1;
using SecureLoginHub.Domain.Mappers;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetApiClientById;

public class GetApiClientByIdQueryHandler : IRequestHandler<GetApiClientByIdQuery, ApiClientDetailsDto>
{
    private readonly IApiClientRepository _apiClientRepository;

    public GetApiClientByIdQueryHandler(IApiClientRepository apiClientRepository)
    {
        _apiClientRepository = apiClientRepository;
    }

    public async Task<ApiClientDetailsDto> Handle(GetApiClientByIdQuery request, CancellationToken cancellationToken)
    {
        var client = await _apiClientRepository.GetByIdAsync(request.Id);
        if (client == null)
            throw new NotFoundBusinessException(Domain.Resources.v1.Message.ApiClientNotFound);
        return client.ToDetailsDto();
    }
}
