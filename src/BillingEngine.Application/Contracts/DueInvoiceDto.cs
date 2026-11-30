namespace BillingEngine.Application.Contracts;

/// <summary>
/// Lightweight projection returned by Dapper for scheduled invoice scans.
/// </summary>
public sealed record DueInvoiceDto(
    Guid InvoiceId,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    long AmountCents,
    DateOnly DueDate,
    int Status);