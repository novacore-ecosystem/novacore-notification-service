using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Application.Features.Channels.Queries.GetChannel;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class GetChannelEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/channels/{channelType}",
                async (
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
            .Produces<ApiResponse<ChannelDto>>();
    }
}
