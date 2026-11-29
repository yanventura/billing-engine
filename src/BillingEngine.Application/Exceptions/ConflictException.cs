namespace BillingEngine.Application.Exceptions;

/// <summary>
/// Represents a uniqueness or state conflict error during command execution
/// </summary>

// Sealed class because inheritance is not allowed
public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base (message) { }
}
