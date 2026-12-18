using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Application.Features.UserNotifications.Queries.GetUserNotification;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications.Admin;

public sealed class GetUserNotificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get User Notification API",
        "",
        "## User story",
        "As a user with the right permission, I can get user notification.",
        "",
        "## Notes",
        "- Requires permission `user-notification:view`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/user-notifications/{id:guid}", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UserNotificationDto>>();
    }
}
