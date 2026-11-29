using BillingEngine.Application.DTOs;
using BillingEngine.Application.Exceptions;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;

namespace BillingEngine.Application.Services;

public interface IInvoiceService
{
    Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default);
    Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<InvoiceResponse>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Orchestrates invoice generation and query use cases.
/// </summary>

public sealed class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IBillingPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;

    public InvoiceService(IInvoiceRepository invoiceRepository, IBillingPlanRepository planRepository, IUnitOfWork unitOfWork)
    {
        _invoiceRepository = invoiceRepository;
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken cancellationToken = default)
    {
        var plan = await _planRepository.GetByIdAsync(request.PlanId, cancellationToken) ?? throw new NotFoundException($"Billing plan '{request.PlanId}' was not found.");

        if (!plan.IsActive)
            throw new InvalidOperationException($"Billing plan '{request.PlanId}' is inactive.");

        var referenceExists = await _invoiceRepository.ExistsByExternalReferenceAsync(request.ExternalReference.Trim(), cancellationToken);
        if (referenceExists)
            throw new ConflictException($"Invoice with external reference '{request.ExternalReference}' already exists.");

        var invoice = new Invoice(plan.Id, plan.CustomerId, plan.AmountCents, request.DueDate, request.ExternalReference);
        await _invoiceRepository.AddAsync(invoice, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(invoice);
    }

    public async Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"Invoice '{id}' was not found.");

        return MapToResponse(invoice);
    }

    public async Task<IReadOnlyList<InvoiceResponse>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        return invoices.Select(MapToResponse).ToList();
    }

    private static InvoiceResponse MapToResponse(Invoice invoice) => 
        new(invoice.Id, invoice.PlanId, invoice.CustomerId, invoice.AmountCents, invoice.DueDate, invoice.Status, invoice.ExternalReference, invoice.PaidAt, invoice.CreatedAt);
}