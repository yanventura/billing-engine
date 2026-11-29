using BillingEngine.Domain.Enums;

namespace BillingEngine.Application.DTOs;

public sealed record CreateInvoiceRequest(Guid PlanId, DateOnly DueDate, string ExternalReference);

public sealed record InvoiceResponse(Guid Id, Guid PlanId, Guid CustomerId, long AmountCents, DateOnly DueData, InvoiceStatus Status, string ExternalReference, DateTime? PaidAt, DateTime CreatedAt);