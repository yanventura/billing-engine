using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Provides PostgreSQL persistence operations for Invoice entities via EF Core.
/// </summary>
public sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly BillingDbContext _context;

    public InvoiceRepository(BillingDbContext context) => _context = context;

    public Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Invoices.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        await _context.Invoices.AsNoTracking()
                               .Where(i => i.CustomerId == customerId)
                               .OrderByDescending(i => i.DueDate)
                               .ToListAsync(cancellationToken);

    public Task<bool> ExistsByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default) =>
        _context.Invoices.AsNoTracking().AnyAsync(i => i.ExternalReference == externalReference, cancellationToken);

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default) =>
        await _context.Invoices.AddAsync(invoice, cancellationToken);

    public Task<Invoice?> GetByExternalReferenceAsync(string externalReference, CancellationToken cancellationToken = default) =>
        _context.Invoices.FirstOrDefaultAsync(i => i.ExternalReference == externalReference, cancellationToken);
}