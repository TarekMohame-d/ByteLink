using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Infrastructure.Persistence;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.PurgeShortUrl;

public class PurgeShortUrlHandler(UrlShortenerDbContext dbContext) : ICommandHandler<PurgeShortUrlCommand>
{
    public async Task<Result> Handle(PurgeShortUrlCommand command, CancellationToken ct)
    {
        var shortUrl = await dbContext.ShortUrls.FirstOrDefaultAsync(
            x => x.Id == command.Id && x.UserId == command.UserId,
            ct
        );

        if (shortUrl is null)
        {
            return Result.Failure(Error.NotFound("ShortUrl.NotFound", "The requested URL was not found."));
        }

        dbContext.ShortUrls.Remove(shortUrl);
        await dbContext.SaveChangesAsync(ct);

        return Result.Success();
    }
}
