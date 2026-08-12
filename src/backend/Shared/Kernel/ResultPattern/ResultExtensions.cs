using Microsoft.AspNetCore.Http;

namespace Shared.Kernel.ResultPattern;

public static class ResultExtensions
{
    public static IResult ToProblemDetails(this Result result)
    {
        if (result.IsSuccess)
        {
            throw new InvalidOperationException("Cannot convert successful result to problem details.");
        }

        var extensions = new Dictionary<string, object?> { { "errorCode", result.Error.Code } };

        if (result.Error is ValidationError validationError)
        {
            return Results.ValidationProblem(
                errors: validationError.Failures,
                title: "Validation Error",
                detail: validationError.Description,
                statusCode: StatusCodes.Status400BadRequest,
                type: "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                extensions: extensions
            );
        }

        (int statusCode, string title, string rfcType) = GetErrorDetails(result.Error.Type);

        return Results.Problem(
            title: title,
            detail: result.Error.Description,
            statusCode: statusCode,
            type: rfcType,
            extensions: extensions
        );
    }

    /// <summary>
    /// Functional Match helper for Minimal APIs handling Result<TValue>.
    /// </summary>
    public static IResult Match<TValue>(this Result<TValue> result, Func<TValue, IResult> onSuccess)
    {
        return result.IsSuccess ? onSuccess(result.Value) : result.ToProblemDetails();
    }

    /// <summary>
    /// Functional Match helper for Minimal APIs handling Result.
    /// </summary>
    public static IResult Match(this Result result, Func<IResult> onSuccess)
    {
        return result.IsSuccess ? onSuccess() : result.ToProblemDetails();
    }

    private static (int StatusCode, string Title, string RfcType) GetErrorDetails(ErrorType errorType) =>
        errorType switch
        {
            ErrorType.Validation or ErrorType.BadRequest => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                "https://tools.ietf.org/html/rfc9110#section-15.5.1"
            ),
            ErrorType.NotFound => (
                StatusCodes.Status404NotFound,
                "Not Found",
                "https://tools.ietf.org/html/rfc9110#section-15.5.5"
            ),
            ErrorType.Conflict => (
                StatusCodes.Status409Conflict,
                "Conflict",
                "https://tools.ietf.org/html/rfc9110#section-15.5.10"
            ),
            ErrorType.Unauthorized => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "https://tools.ietf.org/html/rfc9110#section-15.5.2"
            ),
            ErrorType.Forbidden => (
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "https://tools.ietf.org/html/rfc9110#section-15.5.4"
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Server Error",
                "https://tools.ietf.org/html/rfc9110#section-15.6.1"
            ),
        };
}
