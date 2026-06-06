using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using SecureLoginHub.Domain.Contracts.v1.Services;
using SecureLoginHub.Infra.Cache.Models.v1;
using System.Text.Json;

namespace SecureLoginHub.Infra.Cache.Services.v1;

public class CacheServiceHandler : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly CacheOptions _options;

    public CacheServiceHandler(IMemoryCache cache, IOptions<CacheOptions> options)
    {
        _cache = cache;
        _options = options.Value;
    }

    public Task<T> GetAsync<T>(string key)
    {
        if (_cache.TryGetValue(key, out var value) && value is T typedValue)
            return Task.FromResult(typedValue);

        return Task.FromResult(default(T));
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
    {
        var exp = expiration ?? TimeSpan.FromMinutes(_options.DefaultExpirationMinutes);
        _cache.Set(key, value, exp);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key)
    {
        return Task.FromResult(_cache.TryGetValue(key, out _));
    }
}
