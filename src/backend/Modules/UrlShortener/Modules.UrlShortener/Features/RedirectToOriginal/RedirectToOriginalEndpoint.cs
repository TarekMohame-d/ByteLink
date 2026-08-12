using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.RedirectToOriginal;

public class RedirectToOriginalEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/s/{shortCode}", HandleAsync)
            .WithName("RedirectToOriginal")
            .WithSummary("Redirect to original url.")
            .Produces(StatusCodes.Status302Found)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        string shortCode,
        HttpContext httpContext,
        [FromServices] IQueryHandler<RedirectToOriginalQuery, string> handler,
        CancellationToken ct
    )
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = httpContext.Request.Headers.UserAgent.ToString();
        var referrer = httpContext.Request.Headers.Referer.ToString();

        var query = new RedirectToOriginalQuery(
            shortCode,
            string.IsNullOrWhiteSpace(ipAddress) ? null : ipAddress,
            string.IsNullOrWhiteSpace(userAgent) ? null : userAgent,
            string.IsNullOrWhiteSpace(referrer) ? null : referrer
        );

        var result = await handler.Handle(query, ct);

        return result.Match(url => Results.Redirect(url, permanent: false));
    }
}
