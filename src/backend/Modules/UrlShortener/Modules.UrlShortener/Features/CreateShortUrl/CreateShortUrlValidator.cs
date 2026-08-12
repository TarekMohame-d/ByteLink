using FluentValidation;

namespace Modules.UrlShortener.Features.CreateShortUrl;

public class CreateShortUrlValidator : AbstractValidator<CreateShortUrlRequest>
{
    public CreateShortUrlValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty()
            .WithMessage("Original URL is required")
            .Must(BeValidUrl)
            .WithMessage("Invalid URL");
    }

    private static bool BeValidUrl(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
        {
            return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
        }

        return false;
    }
}
