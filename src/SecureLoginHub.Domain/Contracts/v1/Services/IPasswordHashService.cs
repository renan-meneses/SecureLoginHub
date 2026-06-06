namespace SecureLoginHub.Domain.Contracts.v1.Services;

public interface IPasswordHashService
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
