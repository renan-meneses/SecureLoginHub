using MediatR;
using SecureLoginHub.Domain.Dto.v1.ApiClients;

namespace SecureLoginHub.Infra.Data.Queries.v1.GetApiClientById;

public record GetApiClientByIdQuery(Guid Id) : IRequest<ApiClientDetailsDto>;
