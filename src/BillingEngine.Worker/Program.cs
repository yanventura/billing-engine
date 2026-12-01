using BillingEngine.Infrastructure;
using BillingEngine.Worker;
using BillingEngine.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMessaging(builder.Configuration, bus =>
{
    bus.AddConsumer<InvoiceReminderConsumer>();
});
builder.Services.AddHostedService<InvoiceScannerWorker>();

var host = builder.Build();
host.Run();