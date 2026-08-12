using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.UrlShortener.BackgroundJobs;
using Modules.UrlShortener.Infrastructure.Persistence;
using Modules.UrlShortener.Infrastructure.Services;
using Modules.UrlShortener.Interfaces;

namespace Modules.UrlShortener;

internal static class DependencyInjection
{
    internal static IServiceCollection AddUrlShortenerModuleDI(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddIdentityDbContext(configuration);

        services.AddSingleton<IUrlShortener, SqidsUrlShortener>();

        services.AddDataProtection();
        services.AddSingleton<ICursorEncoder, CursorEncoder>();

        services.AddScoped<SoftDeleteCleanupJob>();

        return services;
    }

    private static IServiceCollection AddIdentityDbContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<UrlShortenerDbContext>(
            (sp, opt) =>
            {
                opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                    .UseSnakeCaseNamingConvention();
            }
        );

        return services;
    }
}
