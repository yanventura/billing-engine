namespace BillingEngine.Application.DTOs;

public sealed record PaymentWebhookPayload(string EventId, string ExternalReference, long AmountCents, DateTime PaidAt);

public sealed record WebhookProcessResponse(string EventId, bool Processed, bool IsDuplicate, string Message);