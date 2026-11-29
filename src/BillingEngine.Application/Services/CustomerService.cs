using BillingEngine.Application.DTOs;
using BillingEngine.Application.Exceptions;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;

namespace BillingEngine.Application.Services;

public interface ICustomerService
{
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
    Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Orchestrates customer registration and lookup use cases.
/// </summary>

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CustomerService(ICustomerRepository customerRepository, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _customerRepository.GetByDocumentAsync(request.Document.Trim(), cancellationToken);
        if (existing is not null)
            throw new ConflictException($"Customer with document '{request.Document}' already exists.");

        var customer = new Customer(request.Name, request.Document, request.Email);
        await _customerRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _customerRepository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"Customer '{id}' was not found.");

        return MapToResponse(customer);
    }

    private static CustomerResponse MapToResponse(Customer customer) => 
        new(customer.Id, customer.Name, customer.Document, customer.Email, customer.CreatedAt);
}