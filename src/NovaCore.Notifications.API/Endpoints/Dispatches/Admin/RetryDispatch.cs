using NovaCore.Notifications.Application.Features.Dispatches.Commands.RetryDispatch;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class RetryDispatchEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Retry Dispatch API",
        "",
        "## User story",
        "As a user with the right permission, I can retry dispatch.",
        "",
        "## Notes",
        "- Requires permission `notification-dispatch:retry`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/dispatches/{id:guid}/retry", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RetryDispatchCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.Retry)
        .WithSummary("Notifications_RetryDispatch")
        .WithDisplayName("Retry Dispatch API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
