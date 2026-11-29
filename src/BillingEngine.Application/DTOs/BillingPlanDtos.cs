using BillingEngine.Domain.Enums;

namespace BillingEngine.Application.DTOs;

public sealed record CreateBillingPlanRequest(Guid CustomerId, string Description, long AmountCents, PaymentMethod PaymentMethod, int BillingDay);

public sealed record BillingPlanResponse(Guid Id, Guid CustomerId, string Description, long AmountCents, PaymentMethod PaymentMethod, int BillingDay, bool IsActive, DateTime CreatedAt);