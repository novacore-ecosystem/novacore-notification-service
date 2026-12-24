using NovaCore.Notifications.Application.Features.UserNotifications.Commands.CreateUserNotification;
using NovaCore.Notifications.Domain.UserNotifications.Enums;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications.Admin;

public sealed record CreateUserNotificationRequest(
    Guid UserId,
    string Category,
    string Type,
    string Title,
    string Body,
    NotificationPriority Priority = NotificationPriority.Normal);

public sealed class CreateUserNotificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create User Notification API",
        "",
        "## User story",
        "As a backend service, I create an in-app notification for one user.",
        "",
        "## Notes",
        "- Requires permission `notification-service:user-notifications:manage`.",
        "- `priority` defaults to `Normal`. `category`, `type`, `title` and `body` are required.",
        "",
        "## Values",
        "- `priority`: `Low` | `Normal` | `High` | `Urgent`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/user-notifications", async (
            [FromBody] CreateUserNotificationRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CreateUserNotificationCommand(
                request.UserId,
                request.Category,
                request.Type,
                request.Title,
                request.Body,
                request.Priority);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("UserNotifications (Admin)")
        .RequirePermissions(
                NotificationsPermissions.UserNotification.Manage)
        .WithSummary("Notifications_CreateUserNotification")
        .WithDisplayName("Create User Notification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
