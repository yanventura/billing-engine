namespace BillingEngine.Application.Contracts;

/// <summary>
/// Event published to RabbitMQ when an invoice requires a payment reminder.
/// </summary>
public sealed record InvoiceReminderEvent(
    Guid InvoiceId,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    long AmountCents,
    DateOnly DueDate,
    string EventType,
    string IdempotencyKey);