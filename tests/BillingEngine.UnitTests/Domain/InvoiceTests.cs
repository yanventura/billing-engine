using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Enums;

namespace BillingEngine.UnitTests.Domain;

/// <summary>
/// Validates state transitions and invariants of the Invoice entity.
/// </summary>
public sealed class InvoiceTests
{
    [Fact]
    public void MarkAsPaid_WhenPending_ShouldTransitionToPaidAndSetPaidAt()
    {
        var invoice = CreateValidInvoice();
        var paidAt = DateTime.UtcNow;

        invoice.MarkAsPaid(paidAt);

        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(paidAt, invoice.PaidAt);
    }

    [Fact]
    public void MarkAsPaid_WhenAlreadyPaid_ShouldBeIdempotentAndPreserveOriginalPaidAt()
    {
        var invoice = CreateValidInvoice();
        var originalPaidAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var secondPaidAt = originalPaidAt.AddHours(2);

        invoice.MarkAsPaid(originalPaidAt);
        invoice.MarkAsPaid(secondPaidAt);

        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(originalPaidAt, invoice.PaidAt);
    }

    [Fact]
    public void MarkAsPaid_WhenCanceled_ShouldThrowInvalidOperationException()
    {
        var invoice = CreateValidInvoice();
        invoice.Cancel();

        Assert.Throws<InvalidOperationException>(() => invoice.MarkAsPaid(DateTime.UtcNow));
    }

    [Fact]
    public void Cancel_WhenAlreadyPaid_ShouldThrowInvalidOperationException()
    {
        var invoice = CreateValidInvoice();
        invoice.MarkAsPaid(DateTime.UtcNow);

        Assert.Throws<InvalidOperationException>(() => invoice.Cancel());
    }

    private static Invoice CreateValidInvoice() =>
        new(Guid.NewGuid(), Guid.NewGuid(), 15000, new DateOnly(2026, 12, 10), "INV-2026-001");
}