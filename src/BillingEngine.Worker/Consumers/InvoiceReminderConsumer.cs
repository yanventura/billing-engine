using BillingEngine.Application.Contracts;
using BillingEngine.Application.Interfaces;
using BillingEngine.Domain.Entities;
using BillingEngine.Domain.Enums;
using BillingEngine.Domain.Interfaces;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace BillingEngine.Worker.Consumers;

/// <summary>
/// Consumes InvoiceReminderEvent messages from RabbitMQ with two-layer idempotency (Redis + PostgreSQL).
/// </summary>
public sealed class InvoiceReminderConsumer : IConsumer<InvoiceReminderEvent>
{
    private static readonly TimeSpan IdempotencyCacheTtl = TimeSpan.FromHours(24);

    private readonly IIdempotencyService _idempotencyService;
    private readonly INotificationLogRepository _logRepository;
    private readonly INotificationSender _notificationSender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<InvoiceReminderConsumer> _logger;

    public InvoiceReminderConsumer(IIdempotencyService idempotencyService,
                                   INotificationLogRepository logRepository,
                                   INotificationSender notificationSender,
                                   IUnitOfWork unitOfWork,
                                   ILogger<InvoiceReminderConsumer> logger)
    {
        _idempotencyService = idempotencyService;
        _logRepository = logRepository;
        _notificationSender = notificationSender;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<InvoiceReminderEvent> context)
    {
        var message = context.Message;
        var ct = context.CancellationToken;

        // Layer 1: Fast in-memory check in Redis.
        if (await _idempotencyService.IsProcessedAsync(message.IdempotencyKey, ct))
        {
            _logger.LogInformation("Duplicate skipped via Redis cache. IdempotencyKey: {Key}", message.IdempotencyKey);
            return;
        }

        // Layer 2: Authoritative ACID check in PostgreSQL.
        if (await _logRepository.ExistsByIdempotencyKeyAsync(message.IdempotencyKey, ct))
        {
            await _idempotencyService.MarkAsProcessedAsync(message.IdempotencyKey, IdempotencyCacheTtl, ct);
            _logger.LogInformation( "Duplicate skipped via PostgreSQL fallback. IdempotencyKey: {Key}", message.IdempotencyKey);
            return;
        }

        var attempt = context.GetRetryAttempt() + 1;

        _logger.LogInformation("Processing {EventType} for Invoice {InvoiceId} (Attempt {Attempt})", message.EventType, message.InvoiceId, attempt);

        await _notificationSender.SendReminderAsync(message, ct);

        var log = new NotificationLog(message.InvoiceId,
                                      message.IdempotencyKey,
                                      message.EventType,
                                      channel: "EMAIL",
                                      status: NotificationStatus.Sent,
                                      attemptCount: attempt);

        try
        {
            await _logRepository.AddAsync(log, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Handles rare concurrent race condition where another consumer inserted the same key simultaneously.
            _logger.LogWarning("Concurrent duplicate insert prevented by database UNIQUE constraint. IdempotencyKey: {Key}",
                               message.IdempotencyKey);
        }

        await _idempotencyService.MarkAsProcessedAsync(message.IdempotencyKey, IdempotencyCacheTtl, ct);
    }
}