using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Provides PostgreSQL persistence for WebhookEvent entities via EF Core.
/// </summary>
public sealed class WebhookEventRepository : IWebhookEventRepository
{
    private readonly BillingDbContext _context;

    public WebhookEventRepository(BillingDbContext context) => _context = context;

    public Task<bool> ExistsByExternalEventIdAsync(string externalEventId, CancellationToken cancellationToken = default) =>
        _context.WebhookEvents.AsNoTracking()
                               .AnyAsync(w => w.ExternalEventId == externalEventId, cancellationToken);

    public async Task AddAsync(WebhookEvent webhookEvent, CancellationToken cancellationToken = default) =>
        await _context.WebhookEvents.AddAsync(webhookEvent, cancellationToken);
}