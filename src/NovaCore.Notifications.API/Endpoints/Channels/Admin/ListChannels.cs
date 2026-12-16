using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Application.Features.Channels.Queries.ListChannels;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class ListChannelsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/channels",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListChannelsQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<ChannelDto[]>.Ok(response);
                })
            .WithTags("Channels (Admin)")
            .RequirePermissions(NotificationsPermissions.Channel.View)
            .WithSummary("Notifications_ListChannels")
            .WithDisplayName("List Channels API")
            .Produces<ApiResponse<ChannelDto[]>>();
    }
}
