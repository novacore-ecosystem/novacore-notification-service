using NovaCore.Notifications.Application.Features.Channels.Commands.DisableChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class DisableChannelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Channel API",
        "",
        "## User story",
        "As an administrator, I stop sending through a channel.",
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
        app.MapPost("/admin/channels/{channelType}/disable", async (
            [FromRoute] ChannelType channelType,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableChannelCommand(channelType, appId);
            await sender.Send(command, ct);
            return ApiResponse<ChannelType>.Ok(channelType);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(NotificationsPermissions.Channel.Manage)
        .WithSummary("Notifications_DisableChannel")
        .WithDisplayName("Disable Channel API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChannelType>>();
    }
}
