using NovaCore.Notifications.Application.Features.Channels.Commands.EnableChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class EnableChannelEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/channels/{channelType}/enable",
                async (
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
            .Produces<ApiResponse<ChannelType>>();
    }
}
