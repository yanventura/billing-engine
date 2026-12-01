using BillingEngine.Application.Contracts;

namespace BillingEngine.Application.Interfaces;

/// <summary>
/// Defines the outbound channel contract for dispatching invoice payment reminders.
/// </summary>
public interface INotificationSender
{
    Task SendReminderAsync(InvoiceReminderEvent reminder, CancellationToken cancellationToken = default);
}