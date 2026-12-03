using BillingEngine.Domain.Entities;

namespace BillingEngine.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for the Invoice aggregate.
/// </summary>

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default);
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default);
    Task<Invoice?> GetByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default);
}