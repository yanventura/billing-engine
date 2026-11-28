using BillingEngine.Domain.Enums;

namespace BillingEngine.Domain.Entities;

/// <summary>
/// Represents an individual charge generated from a billing plan.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class Invoice
{
    public Guid Id { get; private set; }
    public Guid PlanId { get; private set; }
    public Guid CustomerId { get; private set; }
    public long AmountCents { get; private set; }
    public DateOnly DueDate { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public string ExternalReference { get; private set; } = string.Empty; // Default value
    public DateTime? PaidAt { get; private set; } // It can be null
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public BillingPlan? Plan { get; private set; } // It can be null
    public Customer? Customer { get; private set; } // It can be null

    // Parameterless constructor required by EF Core for entity materialization
    private Invoice() { }

    public Invoice(Guid planId, Guid customerId, long amountCents, DateOnly dueDate, string externalReference)
    {
        if (planId == Guid.Empty)
            throw new ArgumentException("PlanId is required.", nameof(planId));

        if (customerId == Guid.Empty)
            throw new ArgumentException("CustomerId is required.", nameof(customerId));

        if (amountCents <= 0)
            throw new ArgumentOutOfRangeException(nameof(amountCents), "Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(externalReference))
            throw new ArgumentException("ExternalReference is required.", nameof(externalReference));

        Id = Guid.NewGuid();
        PlanId = planId;
        CustomerId = customerId;
        AmountCents = amountCents;
        DueDate = dueDate;
        Status = InvoiceStatus.Pending;
        ExternalReference = externalReference.Trim();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    /// <summary>
    /// Transitions the invoice to Paid status when settled via payment webhook.
    /// </summary>
    public void MarkAsPaid(DateTime paidAt)
    {
        if (Status == InvoiceStatus.Paid)
            return;

        if (Status == InvoiceStatus.Canceled)
            throw new InvalidOperationException("Cannot mark a canceled invoice as paid.");

        Status = InvoiceStatus.Paid;
        PaidAt = paidAt;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Transitions a pending invoice to Overdue status after its due date passes.
    /// </summary>
    public void MarkAsOverdue()
    {
        if (Status != InvoiceStatus.Pending)
            return;

        Status = InvoiceStatus.Overdue;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels an unpaid invoice.
    /// </summary>
    public void Cancel()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Cannot cancel an already paid invoice.");

        if (Status == InvoiceStatus.Canceled)
            throw new InvalidOperationException("This invoice is already canceled.");

        Status = InvoiceStatus.Canceled;
        UpdatedAt = DateTime.UtcNow;
    }
}

