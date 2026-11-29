using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Provides PostgreSQL persistence operations for BillingPlan entities via EF Core.
/// </summary>
public sealed class BillingPlanRepository : IBillingPlanRepository
{
    private readonly BillingDbContext _context;

    public BillingPlanRepository(BillingDbContext context) => 
        _context = context;

    public Task<BillingPlan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.BillingPlans.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddAsync(BillingPlan plan, CancellationToken cancellationToken = default) =>
        await _context.BillingPlans.AddAsync(plan, cancellationToken);
}
