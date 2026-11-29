using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Provides PostgreSQL persistence operations for Customer entities via EF Core.
/// </summary>
public sealed class CustomerRepository : ICustomerRepository
{
    private readonly BillingDbContext _context;

    public CustomerRepository(BillingDbContext context) => 
        _context = context;

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => 
        _context.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Customer?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default) =>
        _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Document == document, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
        await _context.Customers.AddAsync(customer, cancellationToken);
}