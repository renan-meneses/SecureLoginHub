namespace SecureLoginHub.Domain.Dto.v1.ApiClients;

public record ValidateAccessKeyResponseDto(Guid Id, string Name, bool IsValid);
