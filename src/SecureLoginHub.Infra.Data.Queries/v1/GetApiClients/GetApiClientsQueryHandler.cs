using MediatR;
using SecureLoginHub.Domain.Contracts.v1.Repositories;
using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Domain.Mappers;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetApiClients;

public class GetApiClientsQueryHandler : IRequestHandler<GetApiClientsQuery, IEnumerable<ApiClientDto>>
{
    private readonly IApiClientRepository _apiClientRepository;

    public GetApiClientsQueryHandler(IApiClientRepository apiClientRepository)
    {
        _apiClientRepository = apiClientRepository;
    }

    public async Task<IEnumerable<ApiClientDto>> Handle(GetApiClientsQuery request, CancellationToken cancellationToken)
    {
        var clients = await _apiClientRepository.GetAllAsync();
        return clients.Select(c => c.ToDto());
    }
}
