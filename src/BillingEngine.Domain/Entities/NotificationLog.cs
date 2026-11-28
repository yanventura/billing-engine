using BillingEngine.Domain.Enums;

namespace BillingEngine.Domain.Entities;

/// <summary>
/// Records reminder dispatch attempts and enforces notification idempotency.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class NotificationLog
{
    public Guid Id { get; private set; }
    public Guid InvoiceId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty; // Default value
    public string EventType { get; private set;  }  = string.Empty; // Default value
    public string Channel { get; private set; } = string.Empty; // Default value
    public NotificationStatus Status { get; private set; }
    public int AttemptCount { get; private set; }
    public DateTime SentAt { get; private set; }
    public string? ErrorMessage { get; private set; } // It can be null

    public Invoice? Invoice { get; private set; } // It can be null

    // Parameterless constructor required by EF Core for entity materialization
    private NotificationLog() { }

    public NotificationLog(Guid invoiceId, string idempotencyKey, string eventType, string channel, NotificationStatus status, int attemptCount, string? errorMessage = null)
    {
        if (invoiceId == Guid.Empty)
            throw new ArgumentException("InvoiceId is required.", nameof(invoiceId));

        if (string.IsNullOrWhiteSpace(idempotencyKey))
            throw new ArgumentException("IdempotencyKey is required.", nameof(idempotencyKey));

        Id = Guid.NewGuid();
        InvoiceId = invoiceId;
        IdempotencyKey = idempotencyKey.Trim();
        EventType = eventType.Trim();
        Channel = channel.Trim();
        Status = status;
        AttemptCount = attemptCount;
        SentAt = DateTime.UtcNow;
        ErrorMessage = errorMessage;
    }
}
