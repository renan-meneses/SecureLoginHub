namespace SecureLoginHub.Domain.Dto.v1.ApiClients;

public record ApiClientDto(Guid Id, string Name, string Status, string Description, DateTime CreatedAt);
