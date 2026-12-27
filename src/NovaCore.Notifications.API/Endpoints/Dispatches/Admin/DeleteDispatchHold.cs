using NovaCore.Notifications.Application.Features.Dispatches.Commands.DeleteDispatchHold;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class DeleteDispatchHoldEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Dispatch Hold API",
        "",
        "## User story",
        "As an operator, I lift a dispatch hold.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:pause`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/dispatch-holds/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteDispatchHoldCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.Pause)
        .WithSummary("Notifications_DeleteDispatchHold")
        .WithDisplayName("Delete Dispatch Hold API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
