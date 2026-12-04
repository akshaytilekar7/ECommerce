using EC.Application.Case.Get;
using EC.Domain.Repositories;
using EC.Persistance.Interceptors;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EC.Persistance.Registration;

public static class ServiceRegistration
{
    public static void AddEcPersistanceServices(this IServiceCollection services, string connectionString, RabbitMqSettings rabbitMqSettings)
    {
        services.AddScoped<DomainEventInterceptor>();

        services.AddDbContext<EcDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(typeof(ServiceRegistration).Assembly.FullName);
            });
            options.AddInterceptors(sp.GetRequiredService<DomainEventInterceptor>());
        });

        services.AddMassTransit(x =>
        {
            x.AddEntityFrameworkOutbox<EcDbContext>(o =>
            {
                o.UseSqlServer();
                o.UseBusOutbox();
            });

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqSettings.Uri, h =>
                {
                    h.Username(rabbitMqSettings.UserName);
                    h.Password(rabbitMqSettings.Password);
                });

                cfg.ConfigureEndpoints(context);
            });

        });

        services.AddScoped<IRepositoryFactory, RepositoryFactory>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICaseReadService, CaseReadService>();
    }
}
