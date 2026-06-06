using MediatR;
using SecureLoginHub.Domain.Dto.v1.ApiClients;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetApiClients;

public record GetApiClientsQuery : IRequest<IEnumerable<ApiClientDto>>;
