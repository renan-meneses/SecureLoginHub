namespace SecureLoginHub.Domain.Dto.v1.Permissions;

public record PermissionDto(Guid Id, string Name, string Description, DateTime CreatedAt, DateTime UpdatedAt);
