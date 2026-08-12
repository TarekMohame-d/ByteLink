using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.PurgeShortUrl;

public record PurgeShortUrlCommand(long Id, Guid UserId) : ICacheInvalidatorCommand
{
    public string[] CacheKeys => [Shared.Constants.CacheKeys.UrlStats(Id)];

    public string? CacheSetKey => Shared.Constants.CacheKeys.UserUrlHistoryTag(UserId.ToString());
}
