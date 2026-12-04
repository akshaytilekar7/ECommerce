using EC.CaseInvestigation.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

Console.Title = "Case Investigation";

var builder = Host.CreateApplicationBuilder(args);

var rabbitMqSettings = builder.Configuration
    .GetSection("RabbitMqSettings")
    .Get<RabbitMqSettings>()
    ?? throw new InvalidOperationException("RabbitMq settings are missing.");

builder.Services.AddEcPersistanceServices(rabbitMqSettings);


var app = builder.Build();
await app.RunAsync();