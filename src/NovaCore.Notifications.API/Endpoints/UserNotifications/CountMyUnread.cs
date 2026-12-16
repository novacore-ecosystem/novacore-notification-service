using NovaCore.Notifications.Application.Features.UserNotifications.Queries.CountMyUnread;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class CountMyUnreadEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/me/notifications/unread-count",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new CountMyUnreadQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<int>.Ok(response);
                })
            .WithTags("UserNotifications")
            .RequireAuthorization()
            .WithSummary("Notifications_CountMyUnread")
            .WithDisplayName("Count My Unread API")
            .Produces<ApiResponse<int>>();
    }
}
