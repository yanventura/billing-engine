namespace BillingEngine.Domain.Entities;

/// <summary>
/// Represents a payer registered in the billing engine.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty; // Default value
    public string Document { get; private set; } = string.Empty; // Default value
    public string Email { get; private set; } = string.Empty; // Default value
    public DateTime CreatedAt { get; private set; }

    // Parameterless constructor required by EF Core for entity materialization
    private Customer() { }

    public Customer(string name, string document, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Customer name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(document))
            throw new ArgumentException("Customer document is required.", nameof(document));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Customer email is required.", nameof(email));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Document = document.Trim();
        Email = email.Trim().ToLowerInvariant();
        CreatedAt = DateTime.UtcNow;
    }
}