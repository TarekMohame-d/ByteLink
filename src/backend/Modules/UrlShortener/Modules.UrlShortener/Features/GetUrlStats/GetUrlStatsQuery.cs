using Shared.Constants;
using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.GetUrlStats;

public record GetUrlStatsQuery(string ShortCode) : ICachedQuery<UrlStatsResponse>
{
    public string CacheKey => CacheKeys.UrlStats(ShortCode);

    public string? CacheSetKey => null;

    public TimeSpan Expiration => TimeSpan.FromMinutes(2);
}

public record DailyClickStat(DateTime Date, long Count);

public record UrlStatsResponse(
    long ShortUrlId,
    string ShortCode,
    string OriginalUrl,
    long TotalClicksLifetime,
    long ClicksToday,
    long ClicksPast7Days,
    long ClicksPast30Days,
    IReadOnlyCollection<DailyClickStat> DailyBreakdown
);
