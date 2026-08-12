using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.Identity.Features.ResetPassword;

public class ResetPasswordEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/reset-password", HandleAsync).WithName("reset-password").WithSummary("Reset password.");
    }

    private static async Task<IResult> HandleAsync(
        ResetPasswordCommand command,
        ICommandHandler<ResetPasswordCommand> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);
        return result.Match(() => Results.Ok());
    }
}
