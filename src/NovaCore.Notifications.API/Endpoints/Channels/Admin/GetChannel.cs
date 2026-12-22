using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Application.Features.Channels.Queries.GetChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class GetChannelEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Channel API",
        "",
        "## User story",
        "As an administrator, I read the configuration of one channel.",
        "",
        "## Notes",
        "- Requires permission `notification-service:channels:view`.",
        "- Route values: `channelType`.",
        "- Secret settings are returned masked as `********`.",
        "",
        "## Values",
        "- `channelType`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/channels/{channelType}", async (
            [FromRoute] ChannelType channelType,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetChannelQuery(channelType, appId);
            var response = await sender.Send(query, ct);
            return ApiResponse<ChannelDto>.Ok(response);
        })
        .WithTags("Channels (Admin)")
        .RequirePermissions(NotificationsPermissions.Channel.View)
        .WithSummary("Notifications_GetChannel")
        .WithDisplayName("Get Channel API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChannelDto>>();
    }
}
