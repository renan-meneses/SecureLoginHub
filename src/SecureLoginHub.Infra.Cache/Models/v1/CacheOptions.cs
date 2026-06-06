namespace SecureLoginHub.Infra.Cache.Models.v1;

public class CacheOptions
{
    public int DefaultExpirationMinutes { get; set; } = 30;
    public int MaxExpirationMinutes { get; set; } = 1440;
}
