using BillingEngine.Domain.Entities;

namespace BillingEngine.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for incoming payment webhook audit and deduplication records.
/// </summary>
public interface IWebhookEventRepository
{
    Task<bool> ExistsByExternalEventIdAsync(string externalEventId, CancellationToken cancellationToken = default);
    Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default);
}