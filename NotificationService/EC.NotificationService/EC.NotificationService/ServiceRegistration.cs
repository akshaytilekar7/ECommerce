using EC.NotificationService.Handlers;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EC.NotificationService;

public static class ServiceRegistration
{
    public static void AddEcPersistanceServices(this IServiceCollection services, string connectionString, RabbitMqSettings rabbitMqSettings)
    {
        // History table also goes in the notification schema so it does not mix with EcDbContext's dbo.__EFMigrationsHistory.
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsHistoryTable("__EFMigrationsHistory", NotificationDbContext.Schema)));

        services.AddMassTransit(x =>
        {
            x.AddConsumers(typeof(CaseCreateHandler).Assembly);

            // Turns the feature on. No UseBusOutbox: this service never publishes from a controller.
            x.AddEntityFrameworkOutbox<NotificationDbContext>(o =>
            {
                o.UseSqlServer();
            });

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqSettings.Uri, h =>
                {
                    h.Username(rabbitMqSettings.UserName);
                    h.Password(rabbitMqSettings.Password);
                });

                // retry policy alwasy on consumer side
                cfg.UseMessageRetry(r => r.Exponential(
                    retryLimit: 3,
                    minInterval: TimeSpan.FromSeconds(1),
                    maxInterval: TimeSpan.FromSeconds(30),
                    intervalDelta: TimeSpan.FromSeconds(2)));

                cfg.ReceiveEndpoint("EC.NotificationService", e =>
                {
                    // Inbox dedupe (InboxState) + consumer outbox. Order matters: it must be set
                    // before ConfigureConsumer so the consumer runs inside the inbox/outbox scope.
                    e.UseEntityFrameworkOutbox<NotificationDbContext>(context);

                    e.ConfigureConsumer<CaseCreateHandler>(context);
                });
            });
        });
    }
}
