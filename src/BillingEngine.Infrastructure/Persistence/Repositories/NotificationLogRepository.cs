using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Provides PostgreSQL persistence for NotificationLog entities via EF Core.
/// </summary>
public sealed class NotificationLogRepository : INotificationLogRepository
{
    private readonly BillingDbContext _context;

    public NotificationLogRepository(BillingDbContext context) => _context = context;

    public Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) =>
        _context.NotificationLogs.AsNoTracking()
                                 .AnyAsync(n => n.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddAsync(NotificationLog log, CancellationToken cancellationToken = default) =>
        await _context.NotificationLogs.AddAsync(log, cancellationToken);
}