using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.PurgeShortUrl;

public class PurgeShortUrlEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/v1/urls/{id:long}/purge", HandleAsync)
            .WithName("PurgeShortUrl")
            .WithSummary("Permanently delete a short URL and all its analytics data.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        [FromRoute] long id,
        ClaimsPrincipal user,
        [FromServices] ICommandHandler<PurgeShortUrlCommand> handler,
        CancellationToken ct
    )
    {
        var userId = user.GetUserId();

        if (!userId.HasValue)
            return Results.Unauthorized();

        var result = await handler.Handle(new PurgeShortUrlCommand(id, userId.Value), ct);

        return result.Match(() => Results.Ok(new { Message = "URL permanently deleted." }));
    }
}
