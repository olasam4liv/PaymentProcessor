using System.Text.Json;
using Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

internal sealed class CacheService : ICacheService
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(5);

    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;

    public CacheService(IMemoryCache memoryCache, IDistributedCache distributedCache)
    {
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        if (_memoryCache.TryGetValue(key, out T? inMemoryValue))
        {
            return inMemoryValue;
        }

        string? cachedJson = await _distributedCache.GetStringAsync(key, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(cachedJson))
        {
            return default;
        }

        T? distributedValue = JsonSerializer.Deserialize<T>(cachedJson, SerializerOptions);
        if (distributedValue is null)
        {
            return default;
        }

        _memoryCache.Set(key, distributedValue, ResolveExpiration(null));
        return distributedValue;
    }

    public async Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        TimeSpan effectiveExpiration = ResolveExpiration(expiration);

        _memoryCache.Set(key, value, effectiveExpiration);

        string serializedValue = JsonSerializer.Serialize(value, SerializerOptions);
        await _distributedCache.SetStringAsync(
            key,
            serializedValue,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = effectiveExpiration
            },
            cancellationToken).ConfigureAwait(false);
    }

    public async Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? expiration = null,
        CancellationToken cancellationToken = default)
    {
        T? cached = await GetAsync<T>(key, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
        {
            return cached;
        }

        T value = await factory(cancellationToken).ConfigureAwait(false);
        await SetAsync(key, value, expiration, cancellationToken).ConfigureAwait(false);
        return value;
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _memoryCache.Remove(key);
        await _distributedCache.RemoveAsync(key, cancellationToken).ConfigureAwait(false);
    }

    private static TimeSpan ResolveExpiration(TimeSpan? expiration)
    {
        return expiration ?? DefaultExpiration;
    }
}
