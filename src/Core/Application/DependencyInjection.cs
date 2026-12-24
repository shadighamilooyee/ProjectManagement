using System.Reflection;
using Application.Common.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var handlerDefinitions = new[]
        {
            typeof(IRequestHandler<,>)
        };

        foreach (var implementationType in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
        {
            foreach (var serviceType in implementationType.GetInterfaces()
                         .Where(i => i.IsGenericType && handlerDefinitions.Contains(i.GetGenericTypeDefinition())))
            {
                services.AddScoped(serviceType, implementationType);
            }
        }

        services.AddScoped<ISender, Sender>();

        return services;
    }
}
