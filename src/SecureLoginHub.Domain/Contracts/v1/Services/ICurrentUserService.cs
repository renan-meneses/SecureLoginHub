namespace SecureLoginHub.Domain.Contracts.v1.Services;

public interface ICurrentUserService
{
    Guid? GetUserId();
    string GetEmail();
    string GetFullName();
    IEnumerable<string> GetRoles();
    IEnumerable<string> GetPermissions();
    bool IsAuthenticated();
}
