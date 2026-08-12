using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.CreateShortUrl;

public class CreateShortUrlEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/urls", HandleAsync)
            .WithName("create-short-url")
            .WithSummary("Create short url.");
    }

    private static async Task<IResult> HandleAsync(
        CreateShortUrlRequest request,
        HttpContext httpContext,
        ICommandHandler<CreateShortUrlCommand, CreateShortUrlResponse> handler,
        CancellationToken ct
    )
    {
        string baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/s";

        var userId = httpContext.User.GetUserId();

        var command = new CreateShortUrlCommand(request.Url, baseUrl, userId);
        var result = await handler.Handle(command, ct);

        return result.Match(response => Results.Ok(response));
    }
}
