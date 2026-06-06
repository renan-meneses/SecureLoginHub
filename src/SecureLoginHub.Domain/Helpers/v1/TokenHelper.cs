namespace SecureLoginHub.Domain.Helpers.v1;

public static class TokenHelper
{
    public static string GenerateSecureToken(int length = 64)
    {
        using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
        var bytes = new byte[length];
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}
