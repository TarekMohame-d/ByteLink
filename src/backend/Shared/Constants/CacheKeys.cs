namespace Shared.Constants;

public static class CacheKeys
{
    public static string UserData(string userId) => $"user-data:{userId}";

    public static string UrlStats(long shortUrlId) => $"url-stats:{shortUrlId}";

    public static string UrlStats(string shortCode) => $"url-stats:{shortCode}";

    public static string UserUrlHistory(string userId, string? cursor, int pageSize, string? searchTerm)
    {
        string normalizedSearch = string.IsNullOrWhiteSpace(searchTerm)
            ? "none"
            : searchTerm.Trim().ToLowerInvariant();

        return $"user-url-history:{userId}:{cursor ?? "first"}:{pageSize}:{normalizedSearch}";
    }

    public static string UserUrlHistoryTag(string userId) => $"user-url-history-tag:{userId}";
}
