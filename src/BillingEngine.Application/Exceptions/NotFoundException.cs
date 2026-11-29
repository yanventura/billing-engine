namespace BillingEngine.Application.Exceptions;

/// <summary>
/// Represents an error when a requested domain resource cannot be found.
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
