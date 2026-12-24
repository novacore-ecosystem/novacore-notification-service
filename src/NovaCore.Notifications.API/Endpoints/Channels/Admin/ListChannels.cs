using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Application.Features.Channels.Queries.ListChannels;

namespace NovaCore.Notifications.API.Endpoints.Channels.Admin;

public sealed class ListChannelsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Channels API",
        "",
        "## User story",
        "As an administrator, I list the delivery channels and whether each is enabled.",
        "",
        "## Notes",
        "- Requires permission `notification-service:channels:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/channels", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ChannelDto[]>>();
    }
}
