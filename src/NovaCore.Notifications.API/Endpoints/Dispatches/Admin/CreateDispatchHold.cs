using NovaCore.Notifications.Application.Features.Dispatches.Commands.CreateDispatchHold;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record CreateDispatchHoldRequest(
    Guid? TenantId,
    Guid? AppId,
    ChannelType? Channel,
    string? ReferenceType,
    string Reason);

public sealed class CreateDispatchHoldEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Dispatch Hold API",
        "",
        "## User story",
        "As an operator, I block dispatches for a tenant, app, channel or reference type.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:manage`.",
        "- `reason` is required. Leave a scope field empty to match everything for it.",
        "",
        "## Values",
        "- `channel`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/dispatch-holds", async (
            [FromBody] CreateDispatchHoldRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateDispatchHoldCommand(
                request.TenantId,
                request.AppId,
                request.Channel,
                request.ReferenceType,
                request.Reason);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
        .WithSummary("Notifications_CreateDispatchHold")
        .WithDisplayName("Create Dispatch Hold API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
