using FluentValidation.Results;

namespace Shared.Kernel.ResultPattern;

public sealed record ValidationError : Error
{
    public Dictionary<string, string[]> Failures { get; }

    public ValidationError(Dictionary<string, string[]> failures)
        : base("Validation.Error", "One or more validation errors occurred.", ErrorType.Validation)
    {
        Failures = failures;
    }

    public static ValidationError FromFailures(IEnumerable<ValidationFailure> failures)
    {
        var errorsDictionary = failures
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        return new ValidationError(errorsDictionary);
    }
}
