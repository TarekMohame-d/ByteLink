using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure.Decorator;
using Shared.Kernel.Messaging;
using Shared.Kernel.Settings;

namespace Shared;

public static class DependencyInjection
{
    public static IServiceCollection AddSharedServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<AdminSettings>(configuration.GetSection("AdminSettings"));
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

        return services;
    }

    public static IServiceCollection AddMessagingDecorators(this IServiceCollection services)
    {
        services.TryDecorate(typeof(IQueryHandler<,>), typeof(CachingQueryDecorator<,>));
        services.TryDecorate(typeof(ICommandHandler<>), typeof(CachingCommandInvalidationDecorator<>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(CommandInvalidationDecorator<,>));

        services.TryDecorate(typeof(ICommandHandler<>), typeof(ValidationCommandHandlerDecorator<>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(ValidationCommandHandlerDecorator<,>));

        services.TryDecorate(typeof(IQueryHandler<,>), typeof(LoggingQueryHandlerDecorator<,>));
        services.TryDecorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandlerDecorator<>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(LoggingCommandHandlerDecorator<,>));

        return services;
    }
}
