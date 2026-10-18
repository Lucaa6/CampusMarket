using System.Reflection;

namespace CampusMarket.Common;

/// <summary>Hand-written CQRS: one request type, one handler, one result.</summary>
public interface IHandler<in TRequest, TResponse>
{
    Result<TResponse> Handle(TRequest request);
}

public static class HandlerRegistration
{
    public static IServiceCollection AddHandlers(this IServiceCollection services, Assembly assembly)
    {
        var handlerInterface = typeof(IHandler<,>);

        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
        foreach (var contract in type.GetInterfaces()
                     .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerInterface))
        {
            services.AddScoped(contract, type);
        }

        return services;
    }
}
