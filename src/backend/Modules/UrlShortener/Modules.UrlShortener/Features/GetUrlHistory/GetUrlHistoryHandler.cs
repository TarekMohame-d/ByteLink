using Microsoft.EntityFrameworkCore;
using Modules.UrlShortener.Infrastructure.Persistence;
using Modules.UrlShortener.Interfaces;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.UrlShortener.Features.GetUrlHistory;

public class GetUrlHistoryHandler(UrlShortenerDbContext dbContext, ICursorEncoder cursorEncoder)
    : IQueryHandler<GetUrlHistoryQuery, PagedUrlHistoryResponse>
{
    private const int MaxPageSize = 50;
    private const int DefaultPageSize = 10;

    public async Task<Result<PagedUrlHistoryResponse>> Handle(GetUrlHistoryQuery query, CancellationToken ct)
    {
        int pageSize = query.PageSize <= 0 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);
        long? numericCursor = cursorEncoder.Decode(query.Cursor);

        var dbQuery = dbContext.ShortUrls.AsNoTracking().Where(x => x.UserId == query.UserId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            string pattern = $"%{query.SearchTerm.Trim()}%";
            dbQuery = dbQuery.Where(x =>
                EF.Functions.ILike(x.OriginalUrl, pattern) || EF.Functions.ILike(x.ShortCode, pattern)
            );
        }

        if (numericCursor.HasValue)
        {
            dbQuery = dbQuery.Where(x => x.Id < numericCursor.Value);
        }

        var rawItems = await dbQuery
            .OrderByDescending(x => x.Id)
            .Take(pageSize + 1)
            .Select(x => new UrlHistoryItemResponse(
                x.Id,
                x.ShortCode,
                x.OriginalUrl,
                x.AccessCount,
                x.Favicon,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        bool hasNextPage = rawItems.Count > pageSize;
        var items = hasNextPage ? rawItems.Take(pageSize).ToList() : rawItems;

        long? lastItemId = hasNextPage && items.Count > 0 ? items[^1].Id : null;
        string? nextCursor = cursorEncoder.Encode(lastItemId);

        var response = new PagedUrlHistoryResponse(
            Items: items,
            NextCursor: nextCursor,
            HasNextPage: hasNextPage,
            PageSize: pageSize
        );

        return Result<PagedUrlHistoryResponse>.Success(response);
    }
}
