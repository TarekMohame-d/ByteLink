using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.UrlShortener.BackgroundJobs;
using Shared.Extensions;

namespace Modules.UrlShortener;

public static class UrlShortenerModuleExtensions
{
    public static IServiceCollection AddUrlShortenerModule(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddUrlShortenerModuleDI(configuration);

        services.AddEndpointsFromAssembly(typeof(UrlShortenerModuleExtensions).Assembly);

        return services;
    }

    public static IEndpointRouteBuilder MapUrlShortenerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(UrlShortenerModuleExtensions).Assembly);

        return app;
    }

    public static IApplicationBuilder UseUrlShortenerModuleBackgroundJobs(this IApplicationBuilder app)
    {
        var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();

        recurringJobManager.AddOrUpdate<SoftDeleteCleanupJob>(
            recurringJobId: "soft-delete-cleanup",
            methodCall: job => job.ProcessAsync(CancellationToken.None),
            cronExpression: Cron.Daily
        );

        return app;
    }
}
