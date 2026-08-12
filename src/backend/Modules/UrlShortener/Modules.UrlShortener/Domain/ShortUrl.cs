using Shared.Kernel.Domain;

namespace Modules.UrlShortener.Domain;

public class ShortUrl : Entity<long>, IAuditable, ISoftDeletable
{
    private ShortUrl() { } // EF Core

    public Guid? UserId { get; private set; }
    public string OriginalUrl { get; private set; } = null!;
    public string ShortCode { get; private set; } = null!;
    public long AccessCount { get; private set; }
    public string? Favicon { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    public static ShortUrl Create(Guid? userId, string originalUrl)
    {
        var shortenedUrl = new ShortUrl
        {
            UserId = userId,
            OriginalUrl = originalUrl,
            ShortCode = string.Empty,
            AccessCount = 0,
            CreatedAtUtc = DateTimeOffset.UtcNow,
        };

        shortenedUrl.CreateFavicon();

        return shortenedUrl;
    }

    public void SetShortCode(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            throw new ArgumentException("Short code cannot be empty.", nameof(shortCode));
        }

        ShortCode = shortCode;
    }

    public void Delete()
    {
        IsDeleted = true;
        DeletedAtUtc = DateTimeOffset.UtcNow;
    }

    public void IncrementAccessCount()
    {
        AccessCount++;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public ShortUrlClick RecordClick(
        string? ipAddress = null,
        string? userAgent = null,
        string? referrer = null
    )
    {
        IncrementAccessCount();
        return ShortUrlClick.Create(Id, ipAddress, userAgent, referrer);
    }

    public void Restore()
    {
        if (!IsDeleted)
        {
            return;
        }

        IsDeleted = false;
        DeletedAtUtc = null;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    private void CreateFavicon()
    {
        if (Uri.TryCreate(OriginalUrl, UriKind.Absolute, out Uri? uriResult))
        {
            Favicon = $"https://www.google.com/s2/favicons?domain={uriResult.Host}";
        }
    }
}
