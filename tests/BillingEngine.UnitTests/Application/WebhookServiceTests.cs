using BillingEngine.Application.DTOs;
using BillingEngine.Application.Services;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Enums;
using BillingEngine.Domain.Interfaces;
using NSubstitute;

namespace BillingEngine.UnitTests.Application;

/// <summary>
/// Validates payment webhook processing rules, idempotency, and amount verification.
/// </summary>
public sealed class WebhookServiceTests
{
    private readonly IWebhookEventRepository _webhookRepository = Substitute.For<IWebhookEventRepository>();
    private readonly IInvoiceRepository _invoiceRepository = Substitute.For<IInvoiceRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly WebhookService _sut; // System Under Test

    public WebhookServiceTests()
    {
        _sut = new WebhookService(_webhookRepository, _invoiceRepository, _unitOfWork);
    }

    [Fact]
    public async Task ProcessPaymentAsync_WhenEventAlreadyProcessed_ShouldReturnDuplicateWithoutSaving()
    {
        var payload = new PaymentWebhookPayload("evt_dup_001", "INV-001", 15000, DateTime.UtcNow);
        _webhookRepository.ExistsByExternalEventIdAsync("evt_dup_001", Arg.Any<CancellationToken>())
                          .Returns(true);

        var result = await _sut.ProcessPaymentAsync(payload, "{}");

        Assert.True(result.IsDuplicate);
        Assert.False(result.Processed);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessPaymentAsync_WhenValid_ShouldMarkInvoicePaidAndPersistAtomically()
    {
        var invoice = new Invoice(Guid.NewGuid(), Guid.NewGuid(), 15000, new DateOnly(2026, 12, 10), "INV-001");
        var paidAt = DateTime.UtcNow;
        var payload = new PaymentWebhookPayload("evt_ok_001", "INV-001", 15000, paidAt);

        _webhookRepository.ExistsByExternalEventIdAsync("evt_ok_001", Arg.Any<CancellationToken>()).Returns(false);
        _invoiceRepository.GetByExternalReferenceAsync("INV-001", Arg.Any<CancellationToken>()).Returns(invoice);

        var result = await _sut.ProcessPaymentAsync(payload, "{\"eventId\":\"evt_ok_001\"}");

        Assert.True(result.Processed);
        Assert.False(result.IsDuplicate);
        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(paidAt, invoice.PaidAt);
        await _webhookRepository.Received(1).AddAsync(Arg.Any<WebhookEvent>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessPaymentAsync_WhenAmountMismatches_ShouldThrowInvalidOperationException()
    {
        var invoice = new Invoice(Guid.NewGuid(), Guid.NewGuid(), 15000, new DateOnly(2026, 12, 10), "INV-001");
        var payload = new PaymentWebhookPayload("evt_bad_001", "INV-001", 9999, DateTime.UtcNow);

        _webhookRepository.ExistsByExternalEventIdAsync("evt_bad_001", Arg.Any<CancellationToken>()).Returns(false);
        _invoiceRepository.GetByExternalReferenceAsync("INV-001", Arg.Any<CancellationToken>()).Returns(invoice);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ProcessPaymentAsync(payload, "{}"));
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}