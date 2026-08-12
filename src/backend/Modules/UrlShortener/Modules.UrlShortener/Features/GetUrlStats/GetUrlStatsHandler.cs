using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Infrastructure.Persistence;
using Modules.UrlShortener.Interfaces;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.GetUrlStats;

public class GetUrlStatsHandler(UrlShortenerDbContext dbContext, IUrlShortener urlShortener)
    : IQueryHandler<GetUrlStatsQuery, UrlStatsResponse>
{
    public async Task<Result<UrlStatsResponse>> Handle(GetUrlStatsQuery query, CancellationToken ct)
    {
        var id = urlShortener.Decode(query.ShortCode);
        if (id is null)
        {
            return Result.Failure<UrlStatsResponse>(
                Error.NotFound("ShortUrl.NotFound", "The short code is invalid or deleted.")
            );
        }
        var shortUrl = await dbContext
            .ShortUrls.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        if (shortUrl is null)
        {
            return Result.Failure<UrlStatsResponse>(
                Error.NotFound("ShortUrl.NotFound", "The requested short URL was not found.")
            );
        }

        var now = DateTimeOffset.UtcNow;
        var startOfToday = new DateTimeOffset(now.Year, now.Month, now.Day, 0, 0, 0, TimeSpan.Zero);
        var last7Days = now.AddDays(-7);
        var last30Days = now.AddDays(-30);

        var clickStats = await dbContext
            .ShortUrlClicks.Where(c => c.ShortUrlId == id && c.ClickedAtUtc >= last30Days)
            .GroupBy(c => 1)
            .Select(g => new
            {
                ClicksToday = g.Count(c => c.ClickedAtUtc >= startOfToday),
                Clicks7Days = g.Count(c => c.ClickedAtUtc >= last7Days),
                Clicks30Days = g.Count(),
            })
            .FirstOrDefaultAsync(ct);

        var rawDailyBreakdown = await dbContext
            .ShortUrlClicks.Where(c => c.ShortUrlId == id && c.ClickedAtUtc >= last30Days)
            .GroupBy(c => c.ClickedAtUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var clickDictionary = rawDailyBreakdown.ToDictionary(x => x.Date.Date, x => x.Count);

        var today = DateTime.UtcNow.Date;
        var startDate = today.AddDays(-29);

        var dailyBreakdown = Enumerable
            .Range(0, 30)
            .Select(offset => startDate.AddDays(offset))
            .Select(date => new DailyClickStat(Date: date, Count: clickDictionary.GetValueOrDefault(date, 0)))
            .OrderByDescending(x => x.Date)
            .ToList();

        var response = new UrlStatsResponse(
            ShortUrlId: shortUrl.Id,
            ShortCode: shortUrl.ShortCode,
            OriginalUrl: shortUrl.OriginalUrl,
            TotalClicksLifetime: shortUrl.AccessCount,
            ClicksToday: clickStats?.ClicksToday ?? 0,
            ClicksPast7Days: clickStats?.Clicks7Days ?? 0,
            ClicksPast30Days: clickStats?.Clicks30Days ?? 0,
            DailyBreakdown: dailyBreakdown
        );

        return Result<UrlStatsResponse>.Success(response);
    }
}
