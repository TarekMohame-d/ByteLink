using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.RestoreShortUrl;

public class RestoreShortUrlEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/urls/{id:long}/restore", HandleAsync)
            .WithName("RestoreShortUrl")
            .WithSummary("Restore a soft-deleted short URL.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        [FromRoute] long id,
        ClaimsPrincipal user,
        [FromServices] ICommandHandler<RestoreShortUrlCommand> handler,
        CancellationToken ct
    )
    {
        var userId = user.GetUserId();
        if (!userId.HasValue)
            return Results.Unauthorized();

        var result = await handler.Handle(new RestoreShortUrlCommand(id, userId.Value), ct);

        return result.Match(() => Results.Ok(new { Message = "URL restored successfully." }));
    }
}
