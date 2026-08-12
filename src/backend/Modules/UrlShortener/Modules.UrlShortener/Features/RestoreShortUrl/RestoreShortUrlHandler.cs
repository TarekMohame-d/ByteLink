using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Infrastructure.Persistence;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.RestoreShortUrl;

public class RestoreShortUrlHandler(UrlShortenerDbContext dbContext) : ICommandHandler<RestoreShortUrlCommand>
{
    public async Task<Result> Handle(RestoreShortUrlCommand command, CancellationToken ct)
    {
        var shortUrl = await dbContext.ShortUrls.FirstOrDefaultAsync(
            x => x.Id == command.Id && x.UserId == command.UserId && x.IsDeleted,
            ct
        );

        if (shortUrl is null)
        {
            return Result.Failure(Error.NotFound("ShortUrl.NotFound", "The soft-deleted URL was not found."));
        }

        shortUrl.Restore();
        await dbContext.SaveChangesAsync(ct);

        return Result.Success();
    }
}
