using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Channels.Commands.DisableChannel;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Channels;

public sealed class DisableChannelEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/channels/{channelType}/disable", async (
            [FromRoute] ChannelType channelType,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DisableChannelCommand(channelType, appId);
            await sender.Send(command, ct);
            return ApiResponse<ChannelType>.Ok(channelType);
        })
        .WithTags("Channels")
        .RequirePermissions(NotificationsPermissions.Channel.Manage)
        .WithSummary("Notifications_DisableChannel")
        .WithDisplayName("Disable Channel API")
        .Produces<ApiResponse<ChannelType>>();
    }
}
