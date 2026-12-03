using BillingEngine.Application.Interfaces;
using BillingEngine.Domain.Interfaces;
using BillingEngine.Infrastructure.Caching;
using BillingEngine.Infrastructure.Persistence;
using BillingEngine.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using BillingEngine.Infrastructure.Notifications;

namespace BillingEngine.Infrastructure;

/// <summary>
/// Registers infrastructure services, persistence, caching, and messaging into the DI container.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<BillingDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BillingDbContext>());
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IBillingPlanRepository, BillingPlanRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IInvoiceReadRepository, InvoiceReadRepository>();
        services.AddScoped<INotificationLogRepository, NotificationLogRepository>();
        services.AddScoped<INotificationSender, SimulatedNotificationSender>();
        services.AddScoped<IWebhookEventRepository, WebhookEventRepository>();

        var redisConnection = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConnection))
        {
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnection));
            services.AddSingleton<IDistributedLockService, RedisDistributedLockService>();
            services.AddSingleton<IIdempotencyService, RedisIdempotencyService>();
        }

        return services;
    }

    public static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration, Action<IBusRegistrationConfigurator>? configureConsumers = null)
    {
        var rabbitHost = configuration["RabbitMQ:Host"] ?? "localhost";
        var rabbitUser = configuration["RabbitMQ:Username"] ?? "billing_mq";
        var rabbitPass = configuration["RabbitMQ:Password"] ?? "billing_mq_pass";

        services.AddMassTransit(bus =>
        {
            bus.SetKebabCaseEndpointNameFormatter();
            configureConsumers?.Invoke(bus);

            bus.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitHost, "/", h =>
                {
                    h.Username(rabbitUser);
                    h.Password(rabbitPass);
                });

                // Retries transient failures 3 times with exponential backoff (2s -> 4s -> 8s) before routing to DLQ (*_error).
                cfg.UseMessageRetry(r => r.Exponential(retryLimit: 3,
                                                       minInterval: TimeSpan.FromSeconds(2),
                                                       maxInterval: TimeSpan.FromSeconds(15),
                                                       intervalDelta: TimeSpan.FromSeconds(2)));

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}