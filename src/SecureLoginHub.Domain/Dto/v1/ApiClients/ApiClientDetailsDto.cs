namespace SecureLoginHub.Domain.Dto.v1.ApiClients;

public record ApiClientDetailsDto(Guid Id, string Name, string Status, string Description, DateTime CreatedAt, DateTime UpdatedAt);
