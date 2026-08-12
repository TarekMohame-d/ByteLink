using FluentValidation;

namespace Modules.UrlShortener.Features.RedirectToOriginal;

public class RedirectToOriginalValidator : AbstractValidator<RedirectToOriginalQuery>
{
    public RedirectToOriginalValidator()
    {
        RuleFor(x => x.ShortCode)
            .NotEmpty()
            .WithMessage("Short code is required.")
            .MaximumLength(16)
            .WithMessage("Invalid short code format.");
    }
}
