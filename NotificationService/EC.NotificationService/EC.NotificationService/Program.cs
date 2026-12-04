using EC.NotificationService;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Prometheus;
using Serilog;

Console.Title = "Notification Service";

var builder = Host.CreateApplicationBuilder(args);

// Serilog replaces the default logger; sinks and levels come from the "Serilog" section in appsettings.
builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

var rabbitMqSettings = builder.Configuration
    .GetSection("RabbitMqSettings")
    .Get<RabbitMqSettings>()
    ?? throw new InvalidOperationException("RabbitMq settings are missing.");

var connectionString = builder.Configuration.GetConnectionString("AppConnectionString")
    ?? throw new InvalidOperationException("AppConnectionString is missing.");

builder.Services.AddEcPersistanceServices(connectionString, rabbitMqSettings);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("ec-notification"))
    .WithTracing(tracing => tracing
        .AddSource("EC.NotificationService") // custom ActivitySource name, if you add manual spans later
        .AddSource("MassTransit") // exports MassTransit's own publish/consume spans
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddOtlpExporter(o => o.Endpoint = new Uri("http://tempo:4317")));

var app = builder.Build();

// No ASP.NET Core pipeline here, so prometheus-net's own lightweight HTTP listener exposes
// /metrics on its own port for Prometheus to scrape.
////var metricServer = new MetricServer(port: 9101);
////metricServer.Start();

await app.RunAsync();