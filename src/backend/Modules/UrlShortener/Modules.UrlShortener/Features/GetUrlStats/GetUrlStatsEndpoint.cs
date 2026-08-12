using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.GetUrlStats;

public class GetUrlStatsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/urls/{shortCode}/stats", HandleAsync)
            .WithName("GetUrlStats")
            .WithSummary("Get usage statistics for a short URL.")
            .Produces<UrlStatsResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        [FromRoute] string shortCode,
        [FromServices] IQueryHandler<GetUrlStatsQuery, UrlStatsResponse> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(new GetUrlStatsQuery(shortCode), ct);

        return result.Match(stats => Results.Ok(stats));
    }
}
