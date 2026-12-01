using BillingEngine.Domain.Entities;

namespace BillingEngine.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for reminder notification logs and idempotency checks.
/// </summary>
public interface INotificationLogRepository
{
    Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);
    Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default);
}