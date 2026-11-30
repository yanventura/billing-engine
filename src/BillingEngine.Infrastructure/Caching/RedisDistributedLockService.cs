using BillingEngine.Application.Interfaces;
using StackExchange.Redis;

namespace BillingEngine.Infrastructure.Caching;

/// <summary>
/// Implements a distributed lock backed by Redis using atomic SET NX and Lua script verification.
/// </summary>
public sealed class RedisDistributedLockService : IDistributedLockService
{
    private const string ReleaseLockScript = """
        if redis.call("get", KEYS[1]) == ARGV[1] then
            return redis.call("del", KEYS[1])
        else
            return 0
        end
        """;

    private readonly IConnectionMultiplexer _redis;

    public RedisDistributedLockService(IConnectionMultiplexer redis) => _redis = redis;

    public async Task<string?> AcquireLockAsync(string key, TimeSpan expiry, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var token = Guid.NewGuid().ToString("N");

        var acquired = await db.StringSetAsync(key, token, expiry, When.NotExists);
        return acquired ? token : null;
    }

    public async Task ReleaseLockAsync(string key, string lockToken, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        await db.ScriptEvaluateAsync(ReleaseLockScript, [key], [lockToken]);
    }
}