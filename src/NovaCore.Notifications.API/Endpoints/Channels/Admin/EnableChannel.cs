using NovaCore.Notifications.Application.Features.Channels.Commands.EnableChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class EnableChannelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Channel API",
        "",
        "## User story",
        "As an administrator, I resume sending through a channel.",
        "",
        "## Notes",
        "- Requires permission `notification-service:channels:manage`.",
        "- Route values: `channelType`.",
        "",
        "## Values",
        "- `channelType`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/channels/{channelType}/enable", async (
            [FromRoute] ChannelType channelType,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new EnableChannelCommand(channelType, appId);
            await sender.Send(command, ct);
            return ApiResponse<ChannelType>.Ok(channelType);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(NotificationsPermissions.Channel.Manage)
        .WithSummary("Notifications_EnableChannel")
        .WithDisplayName("Enable Channel API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChannelType>>();
    }
}
