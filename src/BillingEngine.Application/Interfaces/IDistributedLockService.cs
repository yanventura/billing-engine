namespace BillingEngine.Application.Interfaces;

/// <summary>
/// Provides distributed locking to prevent concurrent execution across multiple worker instances.
/// </summary>
public interface IDistributedLockService
{
    Task<string?> AcquireLockAsync(string key, TimeSpan expiry, CancellationToken cancellationToken = default);
    Task ReleaseLockAsync(string key, string lockToken, CancellationToken cancellationToken = default);
}