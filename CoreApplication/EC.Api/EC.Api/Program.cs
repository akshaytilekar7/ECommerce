using EC.Api.Middleware;
using EC.Application.Registration;
using EC.Persistance.Registration;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Prometheus;
using Serilog;
using StackExchange.Redis;

namespace EC.Api;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            var builder = WebApplication.CreateBuilder(args);

            // Serilog replaces the default logger; sinks and levels come from the "Serilog" section in appsettings.
            builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext());

            // Add services to the container.
            string ecDbConnection = builder.Configuration.GetConnectionString("AppConnectionString")
                ?? throw new InvalidOperationException("Connection string 'AppConnectionString' not found.");

            var rabbitMqSettings = builder.Configuration.GetSection(nameof(RabbitMqSettings)).Get<RabbitMqSettings>();

            builder.Services.AddEcApplicationServices();
            builder.Services.AddEcPersistanceServices(ecDbConnection, rabbitMqSettings);

            builder.Services.AddOpenTelemetry()
                .ConfigureResource(resource => resource.AddService("ec-api"))
                .WithTracing(tracing => tracing
                .AddSource("EC.Api") // custom ActivitySource name, if you add manual spans later
                .AddSource("MassTransit") // exports MassTransit's own publish/consume spans
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddEntityFrameworkCoreInstrumentation()
                .AddOtlpExporter(o => o.Endpoint = new Uri("http://tempo:4317")));

            // Redis is a cache only: never block startup or requests when it is unavailable.
            var redisOptions = ConfigurationOptions.Parse(builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379");
            redisOptions.AbortOnConnectFail = false;
            redisOptions.ConnectTimeout = 1000;
            redisOptions.AsyncTimeout = 500;

            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.ConfigurationOptions = redisOptions;
                options.InstanceName = "ec:";
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Reuse X-Correlation-Id from the caller, or generate one if missing. Must run before
            // UseSerilogRequestLogging so the request log line itself also carries the CorrelationId.
            app.UseMiddleware<CorrelationIdMiddleware>();

            // One structured log line per HTTP request instead of several framework lines.
            app.UseSerilogRequestLogging();

            // Auto-tracks request count/duration/status-code histograms in memory; Prometheus scrapes
            // them from /metrics (MapMetrics below). Must run early so every request is measured.
            app.UseHttpMetrics();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            // Exposes the current in-memory metrics as plain text for Prometheus to scrape.
            app.MapMetrics();

            app.Run();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
