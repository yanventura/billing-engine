using BillingEngine.Application.DTOs;
using BillingEngine.Application.Exceptions;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Interfaces;

namespace BillingEngine.Application.Services;

public interface IWebhookService
{
    Task<WebhookProcessResponse> ProcessPaymentAsync(PaymentWebhookPayload payload, string rawPayload, CancellationToken cancellationToken = default);
}

/// <summary>
/// Processes incoming payment settlement webhooks with idempotency and atomic invoice updates.
/// </summary>
public sealed class WebhookService : IWebhookService
{
    private readonly IWebhookEventRepository _webhookRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public WebhookService(IWebhookEventRepository webhookRepository, IInvoiceRepository invoiceRepository, IUnitOfWork unitOfWork)
    {
        _webhookRepository = webhookRepository;
        _invoiceRepository = invoiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<WebhookProcessResponse> ProcessPaymentAsync(PaymentWebhookPayload payload, string rawPayload, CancellationToken cancellationToken = default)
    {
        // Idempotency check: gateways retry webhooks on timeouts; duplicate events must return 200 OK safely.
        var alreadyProcessed = await _webhookRepository.ExistsByExternalEventIdAsync(payload.EventId, cancellationToken);
        if (alreadyProcessed)
        {
            return new WebhookProcessResponse(payload.EventId,
                                              Processed: false,
                                              IsDuplicate: true,
                                              Message: "Webhook event was already processed.");
        }

        var invoice = await _invoiceRepository.GetByExternalReferenceAsync(payload.ExternalReference, cancellationToken)
            ?? throw new NotFoundException($"Invoice with external reference '{payload.ExternalReference}' was not found.");

        if (invoice.AmountCents != payload.AmountCents)
        {
            throw new InvalidOperationException($"Settlement amount mismatch. Expected {invoice.AmountCents} cents, received {payload.AmountCents} cents.");
        }

        invoice.MarkAsPaid(payload.PaidAt);

        var auditEvent = new WebhookEvent(payload.EventId, rawPayload, signatureValid: true);
        await _webhookRepository.AddAsync(auditEvent, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new WebhookProcessResponse(payload.EventId,
                                          Processed: true,
                                          IsDuplicate: false,
                                          Message: "Invoice settled successfully.");
    }
}