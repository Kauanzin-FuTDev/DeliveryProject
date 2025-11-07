using Domain.Abstractions.Mediator;
using Microsoft.Extensions.DependencyInjection;
using Scrutor; 

namespace IOC.ConteinerOfDependencies;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();

        // Registra todos os handlers automaticamente
        services.Scan(scan => scan
            .FromAssemblyOf<IMediator>()
            .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return services;
    }
}