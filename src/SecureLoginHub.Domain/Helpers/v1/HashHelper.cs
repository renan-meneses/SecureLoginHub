namespace SecureLoginHub.Domain.Helpers.v1;

public static class HashHelper
{
    public static string Sha256(string value)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value));
        return Convert.ToBase64String(bytes);
    }
}
