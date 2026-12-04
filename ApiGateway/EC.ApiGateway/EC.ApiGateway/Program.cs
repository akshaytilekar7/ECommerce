    using System.Threading.RateLimiting;
using Serilog;

namespace EC.ApiGateway;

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

            // Routes + clusters come from the "ReverseProxy" section in appsettings.json.
            builder.Services.AddReverseProxy()
                .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

            // 100 req/min per client IP (see "RateLimiting" section in appsettings.json).
            // Fixed-window, keyed by IP since there's no auth/API key at the gateway yet.
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        builder.Configuration["RateLimiting:WindowSeconds"];

                    Log.Warning("Rate limit exceeded for {ClientIp} on {Path}",
                        context.HttpContext.Connection.RemoteIpAddress,
                        context.HttpContext.Request.Path);

                    await context.HttpContext.Response.WriteAsync(
                        "Rate limit exceeded. Try again later.", token);
                };

                options.AddPolicy("fixed-per-ip", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = builder.Configuration.GetValue<int>("RateLimiting:PermitLimit"),
                            Window = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("RateLimiting:WindowSeconds")),
                            QueueLimit = 0
                        }));
            });

            var app = builder.Build();

            // One structured log line per request instead of several framework lines.
            app.UseSerilogRequestLogging();

            app.UseRateLimiter();

            app.MapReverseProxy().RequireRateLimiting("fixed-per-ip");

            app.Run();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
