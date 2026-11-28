namespace BillingEngine.Domain.Entities;

/// <summary>
/// Stores incoming payment webhook payloads for auditing and replay protection.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class WebhookEvent
{
    public Guid Id { get; private set; }
    public string ExternalEventId { get; private set; } = string.Empty; // Default value
    public string Payload { get; private set; } = string.Empty; // Default value
    public bool SignatureValid { get; private set; }
    public DateTime ProcessedAt { get; private set; }

    // Parameterless constructor required by EF Core for entity materialization
    private WebhookEvent() { }

    public WebhookEvent(string externalEventId, string payload, bool signatureValid)
    {
        if (string.IsNullOrWhiteSpace(externalEventId)) 
            throw new ArgumentNullException("ExternalEventId is required.", nameof(externalEventId));

        Id = Guid.NewGuid();
        ExternalEventId = externalEventId.Trim();
        Payload = payload;
        SignatureValid = signatureValid;
        ProcessedAt = DateTime.UtcNow;
    }
}
