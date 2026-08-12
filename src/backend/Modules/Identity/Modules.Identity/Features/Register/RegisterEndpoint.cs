using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Shared.Extensions;
using Shared.Kernel.Messaging;
using Shared.Kernel.ResultPattern;

namespace Modules.Identity.Features.Register;

public class RegisterEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/register", HandleAsync).WithName("register").WithSummary("Register user.");
    }

    private static async Task<IResult> HandleAsync(
        RegisterCommand command,
        ICommandHandler<RegisterCommand, Guid> handler,
        CancellationToken ct
    )
    {
        var result = await handler.Handle(command, ct);

        return result.Match(x => Results.Created($"user/{x}", x));
    }
}
