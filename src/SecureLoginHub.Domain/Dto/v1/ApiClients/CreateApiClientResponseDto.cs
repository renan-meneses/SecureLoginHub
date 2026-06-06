namespace SecureLoginHub.Domain.Dto.v1.ApiClients;

public record CreateApiClientResponseDto(Guid Id, string Name, string AccessKey, string Status, DateTime CreatedAt);
