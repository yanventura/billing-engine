namespace BillingEngine.Domain.Enums;

/// <sumary>
/// Represents the lifecycle states of a billing invoice.
/// </sumary>

public enum InvoiceStatus
{
    Pending = 1,
    Overdue = 2,
    Paid = 3,
    Canceled = 4
}