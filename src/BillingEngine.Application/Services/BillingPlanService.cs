using BillingEngine.Application.DTOs;
using BillingEngine.Application.Exceptions;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;

namespace BillingEngine.Application.Services;

public interface IBillingPlanService
{
    Task<BillingPlanResponse> CreateAsync(CreateBillingPlanRequest request, CancellationToken cancellationToken = default);
    Task<BillingPlanResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Orchestrates recurring billing plan creation and retrieval use cases.
/// </summary>

public sealed class BillingPlanService : IBillingPlanService
{
    private readonly IBillingPlanRepository _planRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BillingPlanService(IBillingPlanRepository planRepository, ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _planRepository = planRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BillingPlanResponse> CreateAsync(CreateBillingPlanRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken);
        if (customer is null)
            throw new NotFoundException($"Customer '{request.CustomerId}' was not found.");

        var plan = new BillingPlan(request.CustomerId, request.Description, request.AmountCents, request.PaymentMethod, request.BillingDay);
        await _planRepository.AddAsync(plan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(plan);
    }

    public async Task<BillingPlanResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plan = await _planRepository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"Billing plan '{id}' was not found.");

        return MapToResponse(plan);
    }
    private static BillingPlanResponse MapToResponse(BillingPlan plan) => 
        new(plan.Id, plan.CustomerId, plan.Description, plan.AmountCents, plan.PaymentMethod, plan.BillingDay, plan.IsActive, plan.CreatedAt);
}
