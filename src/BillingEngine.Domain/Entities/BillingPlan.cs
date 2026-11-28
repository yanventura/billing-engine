using BillingEngine.Domain.Enums;

namespace BillingEngine.Domain.Entities;

/// <summary>
/// Represents a recurring billing agreement linked to a customer.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class BillingPlan
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Description { get; private set; } = string.Empty; // Default value
    public long AmountCents { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public int BillingDay { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Customer? Customer { get; private set; } // It can be null

    // Parameterless constructor required by EF Core for entity materialization
    private BillingPlan() { }

    public BillingPlan(Guid customerId, string description, long amountCents, PaymentMethod paymentMethod, int billingDay)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentNullException("CustomerId is required.", nameof(customerId));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required", nameof(description));

        if (amountCents <= 0)
            throw new ArgumentOutOfRangeException(nameof(amountCents), "Amount must be greater than zero.");

        if (billingDay is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(billingDay), "Billing day must be between 1 and 28.");

        Id = Guid.NewGuid();
        CustomerId = customerId;
        Description = description.Trim();
        AmountCents = amountCents;
        PaymentMethod = paymentMethod;
        BillingDay = billingDay;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates the billing plan, preventing future invoice generation.
    /// </summary>
    public void Deactivate() => IsActive = false;
}

