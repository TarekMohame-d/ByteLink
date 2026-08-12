namespace Modules.UrlShortener.Interfaces;

public interface IUrlShortener
{
    string Encode(long id);
    long? Decode(string code);
}
