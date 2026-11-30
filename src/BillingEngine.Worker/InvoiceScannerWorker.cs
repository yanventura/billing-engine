using BillingEngine.Application.Contracts;
using BillingEngine.Application.Interfaces;
using MassTransit;

namespace BillingEngine.Worker;

/// <summary>
/// Periodically scans pending and overdue invoices and publishes reminder events to RabbitMQ.
/// </summary>
public sealed class InvoiceScannerWorker : BackgroundService
{
    private const string LockKey = "lock:invoice-scanner";
    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan LockExpiry = TimeSpan.FromSeconds(25);
    private const int DaysAhead = 3;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDistributedLockService _lockService;
    private readonly ILogger<InvoiceScannerWorker> _logger;

    public InvoiceScannerWorker(
        IServiceScopeFactory scopeFactory,
        IDistributedLockService lockService,
        ILogger<InvoiceScannerWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _lockService = lockService;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("InvoiceScannerWorker started. Interval: {Interval}s", ScanInterval.TotalSeconds);

        using var timer = new PeriodicTimer(ScanInterval);

        // Execute immediately on startup, then follow the periodic schedule.
        do
        {
            await RunScanCycleAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunScanCycleAsync(CancellationToken stoppingToken)
    {
        var lockToken = await _lockService.AcquireLockAsync(LockKey, LockExpiry, stoppingToken);
        if (lockToken is null)
        {
            _logger.LogInformation("Scan skipped: another worker instance holds the distributed lock.");
            return;
        }

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var readRepository = scope.ServiceProvider.GetRequiredService<IInvoiceReadRepository>();
            var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var invoices = await readRepository.GetInvoicesForReminderAsync(today, DaysAhead, stoppingToken);

            _logger.LogInformation("Scan found {Count} invoice(s) eligible for reminder.", invoices.Count);

            foreach (var invoice in invoices)
            {
                var eventType = invoice.DueDate < today ? "OVERDUE_REMINDER" : "DUE_SOON_REMINDER";
                var idempotencyKey = $"invoice:{invoice.InvoiceId}:{eventType}:{today:yyyy-MM-dd}";

                var reminderEvent = new InvoiceReminderEvent(
                    invoice.InvoiceId,
                    invoice.CustomerId,
                    invoice.CustomerName,
                    invoice.CustomerEmail,
                    invoice.AmountCents,
                    invoice.DueDate,
                    eventType,
                    idempotencyKey);

                await publishEndpoint.Publish(reminderEvent, stoppingToken);

                _logger.LogInformation(
                    "Published {EventType} for Invoice {InvoiceId} (IdempotencyKey: {Key})",
                    eventType, invoice.InvoiceId, idempotencyKey);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during invoice scan cycle.");
        }
        finally
        {
            await _lockService.ReleaseLockAsync(LockKey, lockToken, stoppingToken);
        }
    }
}