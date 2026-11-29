namespace BillingEngine.Application.DTOs;

public sealed record CreateCustomerRequest(string Name, string Document, string Email);

public sealed record CustomerResponse(Guid Id, string Name, string Document, string Email, DateTime CreatedAt);