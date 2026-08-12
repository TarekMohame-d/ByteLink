using System.Reflection;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Extensions;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpointsFromAssembly(
        this IServiceCollection services,
        Assembly assembly
    )
    {
        services.Scan(scan =>
            scan.FromAssemblies(assembly)
                .AddClasses(classes => classes.AssignableTo<IEndpoint>(), publicOnly: false)
                .AsImplementedInterfaces()
                .WithTransientLifetime()
        );

        return services;
    }

    public static IEndpointRouteBuilder MapEndpointsFromAssembly(
        this IEndpointRouteBuilder app,
        Assembly assembly
    )
    {
        var endpoints = app
            .ServiceProvider.GetServices<IEndpoint>()
            .Where(e => e.GetType().Assembly == assembly);

        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
