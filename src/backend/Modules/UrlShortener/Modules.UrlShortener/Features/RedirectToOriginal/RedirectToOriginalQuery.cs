using Shared.Kernel.Messaging;

namespace Modules.UrlShortener.Features.RedirectToOriginal;

public record RedirectToOriginalQuery(
    string ShortCode,
    string? IpAddress,
    string? UserAgent,
    string? Referrer
) : IQuery<string>;
