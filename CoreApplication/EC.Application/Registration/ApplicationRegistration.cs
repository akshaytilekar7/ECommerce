using EC.Application.Caching;
using EC.Application.Common;
using EC.Application.Customer.Create;
using Microsoft.Extensions.DependencyInjection;

namespace EC.Application.Registration;

public static class ServiceRegistration
{
    public static void AddEcApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICorrelationContext, CorrelationContext>();

        services.AddAutoMapper(configAction =>
        {
            configAction.AddProfile<MapperProfile>();
        });

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CreateCustomerHandler).Assembly);
            cfg.AddOpenBehavior(typeof(CachingBehavior<,>));
        });
    }
}
