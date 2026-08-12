namespace Modules.UrlShortener.Interfaces;

public interface ICursorEncoder
{
    string? Encode(long? id);
    long? Decode(string? cursor);
}
