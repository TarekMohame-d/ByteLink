using Modules.UrlShortener.Domain;
using Modules.UrlShortener.Infrastructure.Persistence;
using Modules.UrlShortener.Interfaces;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.CreateShortUrl;

public class CreateShortUrlHandler(UrlShortenerDbContext dbContext, IUrlShortener urlShortener)
    : ICommandHandler<CreateShortUrlCommand, CreateShortUrlResponse>
{
    public async Task<Result<CreateShortUrlResponse>> Handle(
        CreateShortUrlCommand command,
        CancellationToken ct
    )
    {
        var shortUrl = ShortUrl.Create(command.UserId, command.OriginalUrl);

        dbContext.ShortUrls.Add(shortUrl);

        await dbContext.SaveChangesAsync(ct);

        string shortCode = urlShortener.Encode(shortUrl.Id);
        shortUrl.SetShortCode(shortCode);

        await dbContext.SaveChangesAsync(ct);

        string fullShortUrl = $"{command.BaseUrl.TrimEnd('/')}/{shortCode}";

        var response = new CreateShortUrlResponse(
            shortUrl.Id,
            shortUrl.OriginalUrl,
            fullShortUrl,
            shortUrl.ShortCode,
            shortUrl.CreatedAtUtc,
            shortUrl.Favicon
        );

        return Result<CreateShortUrlResponse>.Success(response);
    }
}
