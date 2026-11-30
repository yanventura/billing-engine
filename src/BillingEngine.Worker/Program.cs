using BillingEngine.Infrastructure;
using BillingEngine.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMessaging(builder.Configuration);
builder.Services.AddHostedService<InvoiceScannerWorker>();

var host = builder.Build();
host.Run();