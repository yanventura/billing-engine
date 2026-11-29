using BillingEngine.Domain.Entities;

namespace BillingEngine.Domain.Interfaces;

/// <summary>
/// Defines persistence operations for the BillingPlan aggregate.
/// </summary>

public interface IBillingPlanRepository
{
    Task<BillingPlan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(BillingPlan plan, CancellationToken cancellationToken = default);
}