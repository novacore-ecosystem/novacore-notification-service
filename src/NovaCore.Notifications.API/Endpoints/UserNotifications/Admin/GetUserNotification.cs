using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Application.Features.UserNotifications.Queries.GetUserNotification;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications.Admin;

public sealed class GetUserNotificationEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/user-notifications/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetUserNotificationQuery(id);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<UserNotificationDto>.Ok(response);
                })
            .WithTags("UserNotifications (Admin)")
            .RequirePermissions(NotificationsPermissions.UserNotification.View)
            .WithSummary("Notifications_GetUserNotification")
            .WithDisplayName("Get User Notification API")
            .Produces<ApiResponse<UserNotificationDto>>();
    }
}
