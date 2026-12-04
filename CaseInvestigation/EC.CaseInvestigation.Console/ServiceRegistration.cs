using EC.CaseInvestigation.Console.Handlers;
using EC.Message.Commands;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace EC.CaseInvestigation.Console;

public static class ServiceRegistration
{
    public static void AddEcPersistanceServices(this IServiceCollection services, RabbitMqSettings rabbitMqSettings)
    {
        EndpointConvention.Map<StartScreeningCommand>(new Uri("queue:EC.ScreeningService"));

        services.AddMassTransit(x =>
        {
            x.AddConsumers(typeof(CaseCreateHandler).Assembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqSettings.Uri, h =>
                {
                    h.Username(rabbitMqSettings.UserName);
                    h.Password(rabbitMqSettings.Password);
                });


                cfg.ReceiveEndpoint("EC.CaseInvestigation", e =>
                {
                    e.ConfigureConsumer<CaseCreateHandler>(context);
                });
            });


        });
    }
}