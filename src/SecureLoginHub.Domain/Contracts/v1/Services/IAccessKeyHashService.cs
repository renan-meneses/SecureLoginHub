namespace SecureLoginHub.Domain.Contracts.v1.Services;

public interface IAccessKeyHashService
{
    string Hash(string accessKey);
    bool Verify(string accessKey, string hash);
}
