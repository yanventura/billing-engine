namespace BillingEngine.Domain.Interfaces;

/// <sumary>
/// Coordinates atomic persistence of changes across repositories
/// </sumary>

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken canceellationToken = default);
}