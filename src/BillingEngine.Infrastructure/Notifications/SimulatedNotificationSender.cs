using BillingEngine.Application.Contracts;
using BillingEngine.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace BillingEngine.Infrastructure.Notifications;

/// <summary>
/// Simulates outbound email/webhook reminder delivery, supporting deterministic failure triggers for resilience testing.
/// </summary>
public sealed class SimulatedNotificationSender : INotificationSender
{
    private readonly ILogger<SimulatedNotificationSender> _logger;

    public SimulatedNotificationSender(ILogger<SimulatedNotificationSender> logger) => _logger = logger;

    public Task SendReminderAsync(InvoiceReminderEvent reminder, CancellationToken cancellationToken = default)
    {
        // Deterministic failure trigger to validate Retry (Exponential Backoff) and DLQ routing.
        if (reminder.CustomerEmail.EndsWith("@fail.test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Simulated outbound provider failure for recipient '{reminder.CustomerEmail}'.");
        }

        var formattedAmount = (reminder.AmountCents / 100.0m).ToString("F2");

        _logger.LogInformation("[SIMULATED EMAIL] To: {Email} | Customer: {Name} | Type: {EventType} | Amount: R$ {Amount} | DueDate: {DueDate}",
                               reminder.CustomerEmail,
                               reminder.CustomerName,
                               reminder.EventType,
                               formattedAmount,
                               reminder.DueDate);

        return Task.CompletedTask;
    }
}