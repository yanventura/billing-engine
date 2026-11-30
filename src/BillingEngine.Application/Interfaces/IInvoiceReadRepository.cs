using BillingEngine.Application.Contracts;

namespace BillingEngine.Application.Interfaces;

/// <summary>
/// Provides high-throughput read-only queries for invoice batch processing.
/// </summary>
public interface IInvoiceReadRepository
{
    Task<IReadOnlyList<DueInvoiceDto>> GetInvoicesForReminderAsync(DateOnly referenceDate, int daysAhead, CancellationToken cancellationToken = default);
}