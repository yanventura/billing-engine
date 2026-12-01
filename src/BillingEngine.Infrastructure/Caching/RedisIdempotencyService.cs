using BillingEngine.Application.Interfaces;
using StackExchange.Redis;

namespace BillingEngine.Infrastructure.Caching;

/// <summary>
/// Stores processed idempotency keys in Redis to short-circuit duplicate event handling.
/// </summary>
public sealed class RedisIdempotencyService : IIdempotencyService
{
    private readonly IConnectionMultiplexer _redis;

    public RedisIdempotencyService(IConnectionMultiplexer redis) => _redis = redis;

    public async Task<bool> IsProcessedAsync(string key, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        return await db.KeyExistsAsync($"idempotency:{key}");
    }

    public async Task MarkAsProcessedAsync(string key, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        await db.StringSetAsync($"idempotency:{key}", "1", ttl);
    }
}