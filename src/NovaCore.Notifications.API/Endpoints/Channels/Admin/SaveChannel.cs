using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed record SaveChannelRequest(
    string DisplayName,
    Dictionary<string, string> Settings);

public sealed class SaveChannelEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPut(
                "/admin/channels/{channelType}",
                async (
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
            .Produces<ApiResponse<ChannelType>>();
    }
}
