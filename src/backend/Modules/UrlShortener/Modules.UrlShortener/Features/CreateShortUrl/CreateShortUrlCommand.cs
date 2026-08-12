using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.CreateShortUrl;

public record CreateShortUrlCommand(string OriginalUrl, string BaseUrl, Guid? UserId)
    : ICacheInvalidatorCommand<CreateShortUrlResponse>
{
    public string[] CacheKeys => [];

    public string? CacheSetKey =>
        UserId.HasValue ? Shared.Constants.CacheKeys.UserUrlHistoryTag(UserId.Value.ToString()) : null;
}

public record CreateShortUrlRequest(string Url);

public record CreateShortUrlResponse(
    long Id,
    string OriginalUrl,
    string ShortUrl,
    string ShortCode,
    DateTimeOffset CreatedAtUtc,
    string? Favicon
);
