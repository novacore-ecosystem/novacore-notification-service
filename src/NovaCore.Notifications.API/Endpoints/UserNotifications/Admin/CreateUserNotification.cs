using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.UserNotifications.Commands.CreateUserNotification;
using NovaCore.Notifications.Domain.Enums;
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
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/user-notifications",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}
