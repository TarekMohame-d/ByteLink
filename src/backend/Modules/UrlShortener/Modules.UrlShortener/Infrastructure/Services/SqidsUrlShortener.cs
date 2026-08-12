using Modules.UrlShortener.Interfaces;
using Sqids;

namespace Modules.UrlShortener.Infrastructure.Services;

public class SqidsUrlShortener : IUrlShortener
{
    private readonly SqidsEncoder<long> _encoder;

    public SqidsUrlShortener()
    {
        _encoder = new SqidsEncoder<long>(new SqidsOptions { MinLength = 8 });
    }

    /// <summary>
    /// Converts an auto-incrementing Database ID into a short string.
    /// </summary>
    public string Encode(long id)
    {
        if (id < 0)
            throw new ArgumentOutOfRangeException(nameof(id), "ID must be a non-negative number.");

        return _encoder.Encode(id);
    }

    /// <summary>
    /// Decodes a short string back into the original Database ID.
    /// Returns null if the code is invalid.
    /// </summary>
    public long? Decode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return null;

        var result = _encoder.Decode(code);

        return result.Count > 0 ? result[0] : null;
    }
}
