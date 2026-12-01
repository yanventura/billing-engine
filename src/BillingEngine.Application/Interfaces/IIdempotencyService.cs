namespace BillingEngine.Application.Interfaces;

/// <summary>
/// Provides fast in-memory idempotency verification backed by distributed cache.
/// </summary>
public interface IIdempotencyService
{
    Task<bool> IsProcessedAsync(string key, CancellationToken cancellationToken = default);
    Task MarkAsProcessedAsync(string key, TimeSpan ttl, CancellationToken cancellationToken = default);
}