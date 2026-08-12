using Shared.Kernel.Domain;

namespace Modules.UrlShortener.Domain;

public class ShortUrlClick : Entity<long>
{
    private ShortUrlClick() { } // EF Core

    public long ShortUrlId { get; private set; }
    public DateTimeOffset ClickedAtUtc { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? Referrer { get; private set; }

    public static ShortUrlClick Create(
        long shortUrlId,
        string? ipAddress = null,
        string? userAgent = null,
        string? referrer = null
    )
    {
        return new ShortUrlClick
        {
            ShortUrlId = shortUrlId,
            ClickedAtUtc = DateTimeOffset.UtcNow,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            Referrer = referrer,
        };
    }
}
