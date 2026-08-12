using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.RestoreShortUrl;

public record RestoreShortUrlCommand(long Id, Guid UserId) : ICacheInvalidatorCommand
{
    public string[] CacheKeys => [Shared.Constants.CacheKeys.UrlStats(Id)];

    public string? CacheSetKey => Shared.Constants.CacheKeys.UserUrlHistoryTag(UserId.ToString());
}
