using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Extensions;

namespace Modules.Identity;

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddIdentityModuleDI(configuration);

        services.AddEndpointsFromAssembly(typeof(IdentityModuleExtensions).Assembly);

        return services;
    }

    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/identity").WithTags("Identity");

        group.MapEndpointsFromAssembly(typeof(IdentityModuleExtensions).Assembly);

        return app;
    }

    // public static IApplicationBuilder UseIdentityModuleBackgroundJobs(
    //     this WebApplication app,
    //     IWebHostEnvironment environment
    // )
    // {
    //     if (environment.IsEnvironment("Testing"))
    //         return app;

    //     IRecurringJobManager recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();

    //     recurringJobManager.AddOrUpdate<ProcessIdentityOutboxJob>(
    //         "identity-outbox-processor",
    //         job => job.ProcessPendingMessagesAsync(),
    //         "*/15 * * * * *" // Run every 15 seconds
    //     );

    //     return app;
    // }
}
