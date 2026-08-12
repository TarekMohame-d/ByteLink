using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using Modules.UrlShortener.Interfaces;

namespace Modules.UrlShortener.Infrastructure.Services;

public class CursorEncoder(IDataProtectionProvider provider) : ICursorEncoder
{
    private readonly IDataProtector _protector = provider.CreateProtector("Modules.UrlShortener.Cursor.v1");

    public string? Encode(long? id)
    {
        if (id is null)
            return null;

        string rawPayload = id.Value.ToString();

        string protectedPayload = _protector.Protect(rawPayload);

        byte[] bytes = Encoding.UTF8.GetBytes(protectedPayload);
        return WebEncoders.Base64UrlEncode(bytes);
    }

    public long? Decode(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
            return null;

        try
        {
            byte[] bytes = WebEncoders.Base64UrlDecode(cursor);
            string protectedPayload = Encoding.UTF8.GetString(bytes);

            string rawPayload = _protector.Unprotect(protectedPayload);

            return long.TryParse(rawPayload, out long id) ? id : null;
        }
        catch (CryptographicException)
        {
            return null;
        }
        catch (FormatException)
        {
            return null;
        }
    }
}
