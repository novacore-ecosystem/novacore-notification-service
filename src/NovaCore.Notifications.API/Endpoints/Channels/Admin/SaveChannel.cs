using NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed record SaveChannelRequest(
    string DisplayName,
    Dictionary<string, string> Settings);

public sealed class SaveChannelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Save Channel API",
        "",
        "## User story",
        "As an administrator, I configure a delivery channel such as email or Telegram.",
        "",
        "## Notes",
        "- Requires permission `notification-service:channels:manage`.",
        "- Route values: `channelType`.",
        "- Only channels that can be configured are accepted. `displayName` and `settings` are required.",
        "- Telegram needs a bot token; Email needs a valid sender.",
        "- Send the real secrets the first time. Later, send `********` for a secret to keep its stored value.",
        "",
        "## Values",
        "- `channelType`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/channels/{channelType}", async (
            [FromRoute] ChannelType channelType,
            [FromQuery] Guid? appId,
            [FromBody] SaveChannelRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SaveChannelCommand(
                channelType,
                appId,
                request.DisplayName,
                request.Settings);
            await sender.Send(command, ct);
            return ApiResponse<ChannelType>.Ok(channelType);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(NotificationsPermissions.Channel.Manage)
        .WithSummary("Notifications_SaveChannel")
        .WithDisplayName("Save Channel API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChannelType>>();
    }
}
