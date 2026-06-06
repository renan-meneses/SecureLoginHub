namespace SecureLoginHub.Infra.Cache.Models.v1;

public class CacheSettings
{
    public string Provider { get; set; } = "InMemory";
    public string ConnectionString { get; set; }
    public int DefaultExpirationMinutes { get; set; } = 30;
}
