using NovaCore.Notifications.Application.Features.Dispatches.Commands.PauseDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record PauseDispatchesRequest(
    string Reason,
    DispatchFilter? Filter);

public sealed class PauseDispatchesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Pause Dispatches API",
        "",
        "## User story",
        "As a user with the right permission, I can pause dispatches.",
        "",
        "## Notes",
        "- Requires permission `notification-dispatch:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/dispatches/pause", async (
            [FromBody] PauseDispatchesRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PauseDispatchesCommand(
                request.Filter ?? new(),
                request.Reason);
            var count = await sender.Send(command, ct);
            return ApiResponse<long>.Ok(count);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
        .WithSummary("Notifications_PauseDispatches")
        .WithDisplayName("Pause Dispatches API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<long>>();
    }
}
