using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace EC.Application.Caching;

/// <summary>
/// Cache-aside for every query implementing <see cref="ICachedQuery"/>.
/// Redis is an optimisation only: any cache failure falls back to the database.
/// </summary>
internal sealed class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, ICachedQuery
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

    public CachingBehavior(IDistributedCache cache, ILogger<CachingBehavior<TRequest, TResponse>> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var cached = await TryGetAsync(request.CacheKey, cancellationToken);
        if (cached is not null)
        {
            _logger.LogDebug("Cache hit {CacheKey}", request.CacheKey);
            return cached;
        }

        _logger.LogDebug("Cache miss {CacheKey}", request.CacheKey);
        var response = await next(cancellationToken);

        // Not-found (null) is not cached.
        if (response is not null)
        {
            await TrySetAsync(request, response, cancellationToken);
        }

        return response;
    }

    private async Task<TResponse?> TryGetAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            var json = await _cache.GetStringAsync(key, cancellationToken);
            return json is null ? default : JsonSerializer.Deserialize<TResponse>(json);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Redis down, timeout, or stale/incompatible payload: treat as a miss.
            _logger.LogWarning(ex, "Cache read failed for {CacheKey}, falling back to database", key);
            return default;
        }
    }

    private async Task TrySetAsync(TRequest request, TResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = request.Expiration };
            await _cache.SetStringAsync(request.CacheKey, JsonSerializer.Serialize(response), options, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Cache write failed for {CacheKey}", request.CacheKey);
        }
    }
}
