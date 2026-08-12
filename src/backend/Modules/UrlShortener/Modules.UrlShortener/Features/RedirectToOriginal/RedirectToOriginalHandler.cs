using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Infrastructure.Persistence;
using Modules.UrlShortener.Interfaces;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.RedirectToOriginal;

public class RedirectToOriginalHandler(UrlShortenerDbContext dbContext, IUrlShortener urlShortener)
    : IQueryHandler<RedirectToOriginalQuery, string>
{
    public async Task<Result<string>> Handle(RedirectToOriginalQuery query, CancellationToken ct)
    {
        long? id = urlShortener.Decode(query.ShortCode);
        if (id is null)
        {
            return Result.Failure<string>(
                Error.NotFound("ShortUrl.NotFound", "The short code is invalid or expired.")
            );
        }

        var shortUrl = await dbContext.ShortUrls.FirstOrDefaultAsync(
            x => x.Id == id.Value && !x.IsDeleted,
            ct
        );

        if (shortUrl is null)
        {
            return Result.Failure<string>(
                Error.NotFound("ShortUrl.NotFound", "The requested short URL was not found.")
            );
        }

        var clickEvent = shortUrl.RecordClick(query.IpAddress, query.UserAgent, query.Referrer);

        dbContext.ShortUrlClicks.Add(clickEvent);

        await dbContext.SaveChangesAsync(ct);

        return Result<string>.Success(shortUrl.OriginalUrl);
    }
}
