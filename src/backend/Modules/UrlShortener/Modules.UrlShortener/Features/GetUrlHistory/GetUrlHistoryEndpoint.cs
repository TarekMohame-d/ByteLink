using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.GetUrlHistory;

public class GetUrlHistoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/urls", HandleAsync)
            .WithName("GetUrlHistory")
            .WithSummary("Get paginated URL history for the authenticated user.")
            .RequireAuthorization()
            .Produces<PagedUrlHistoryResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> HandleAsync(
        ClaimsPrincipal user,
        [FromQuery] string? cursor,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? searchTerm = null,
        [FromServices] IQueryHandler<GetUrlHistoryQuery, PagedUrlHistoryResponse> handler = null!,
        CancellationToken ct = default
    )
    {
        // Extract UserId from Claims
        var userId = user.GetUserId();
        if (!userId.HasValue)
            return Results.Unauthorized();

        var query = new GetUrlHistoryQuery(userId.Value, cursor, pageSize, searchTerm);
        var result = await handler.Handle(query, ct);

        return result.Match(response => Results.Ok(response));
    }
}
