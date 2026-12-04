namespace EC.Application.Caching;

/// <summary>
/// Marks a query whose response can be served from the distributed cache (cache-aside).
/// </summary>
public interface ICachedQuery
{
    string CacheKey { get; }

    TimeSpan Expiration { get; }
}
