using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.Identity.Features.ForgetPassword;

public class ForgetPasswordEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/forget-password", HandleAsync)
            .RequireEmailLimit()
            .WithName("forget-password")
            .WithSummary("Send email to reset password.");
    }

    private static async Task<IResult> HandleAsync(
        ForgetPasswordCommand command,
        ICommandHandler<ForgetPasswordCommand> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);

        return result.Match(() => Results.Ok());
    }
}
