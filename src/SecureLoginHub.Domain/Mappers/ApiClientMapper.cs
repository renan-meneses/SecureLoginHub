using SecureLoginHub.Domain.Dto.v1.ApiClients;
using SecureLoginHub.Domain.Entities.v1;

namespace SecureLoginHub.Domain.Mappers;

public static class ApiClientMapper
{
    public static ApiClientDto ToDto(this ApiClient apiClient)
    {
        return new ApiClientDto(apiClient.Id, apiClient.Name, apiClient.Status, apiClient.Description, apiClient.CreatedAt);
    }

    public static ApiClientDetailsDto ToDetailsDto(this ApiClient apiClient)
    {
        return new ApiClientDetailsDto(apiClient.Id, apiClient.Name, apiClient.Status, apiClient.Description, apiClient.CreatedAt, apiClient.UpdatedAt);
    }
}
