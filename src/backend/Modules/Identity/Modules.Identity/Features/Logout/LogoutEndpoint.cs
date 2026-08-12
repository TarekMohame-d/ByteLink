using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Constants;
using Shared.Extensions;
using Shared.Kernel.Messaging;

namespace Modules.Identity.Features.Logout;

public class LogoutEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/logout", HandleAsync).WithName("logout").WithSummary("Logout user.");
    }

    private static async Task<IResult> HandleAsync(
        ICommandHandler<LogoutCommand> handler,
        HttpContext httpContext,
        CancellationToken ct
    )
    {
        var refreshToken = httpContext.Request.Cookies[CookieKeys.RefreshToken];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            await handler.Handle(new LogoutCommand(refreshToken), ct);
        }

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(-1),
        };

        httpContext.Response.Cookies.Delete(CookieKeys.AccessToken, cookieOptions);
        httpContext.Response.Cookies.Delete(CookieKeys.RefreshToken, cookieOptions);

        return Results.NoContent();
    }
}
