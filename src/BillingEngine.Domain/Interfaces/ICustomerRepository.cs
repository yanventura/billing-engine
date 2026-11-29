using BillingEngine.Domain.Entities;

namespace BillingEngine.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for the Customer aggregate.
/// </summary>

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Customer?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default);
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
}