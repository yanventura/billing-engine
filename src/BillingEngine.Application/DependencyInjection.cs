using BillingEngine.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BillingEngine.Application;

/// <summary>
/// Registers application use case services into the dependency injection container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IBillingPlanService, BillingPlanService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IWebhookService, WebhookService>();

        return services;
    }
}
