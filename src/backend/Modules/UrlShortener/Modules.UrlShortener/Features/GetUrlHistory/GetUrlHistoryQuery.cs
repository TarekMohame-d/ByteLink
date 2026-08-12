using Shared.Constants;
using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.GetUrlHistory;

public record GetUrlHistoryQuery(Guid UserId, string? Cursor, int PageSize = 10, string? SearchTerm = null)
    : ICachedQuery<PagedUrlHistoryResponse>
{
    public string CacheKey => CacheKeys.UserUrlHistory(UserId.ToString(), Cursor, PageSize, SearchTerm);

    public string? CacheSetKey => CacheKeys.UserUrlHistoryTag(UserId.ToString());

    public TimeSpan Expiration => TimeSpan.FromMinutes(5);
}

public record UrlHistoryItemResponse(
    long Id,
    string ShortCode,
    string OriginalUrl,
    long AccessCount,
    string? Favicon,
    DateTimeOffset CreatedAtUtc
);

public record PagedUrlHistoryResponse(
    IReadOnlyCollection<UrlHistoryItemResponse> Items,
    string? NextCursor,
    bool HasNextPage,
    int PageSize
);
