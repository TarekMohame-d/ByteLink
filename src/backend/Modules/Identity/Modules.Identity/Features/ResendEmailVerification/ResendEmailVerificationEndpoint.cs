using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.Identity.Features.ResendEmailVerification;

public class ResendEmailVerificationEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/resend-verification", HandleAsync)
            .RequireEmailLimit()
            .WithName("resend-verification")
            .WithSummary("Resend email verification.");
    }

    private static async Task<IResult> HandleAsync(
        ResendEmailVerificationCommand command,
        ICommandHandler<ResendEmailVerificationCommand> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);
        return result.Match(() => Results.Ok());
    }
}
