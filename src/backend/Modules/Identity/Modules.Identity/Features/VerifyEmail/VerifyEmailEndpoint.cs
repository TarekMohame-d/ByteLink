using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.Identity.Features.VerifyEmail;

public class VerifyEmailEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/verify-email", HandleAsync).WithName("verify-email").WithSummary("Verify email.");
    }

    private static async Task<IResult> HandleAsync(
        VerifyEmailCommand command,
        ICommandHandler<VerifyEmailCommand> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);
        return result.Match(() => Results.Ok());
    }
}
