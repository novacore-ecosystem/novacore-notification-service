using NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkAllNotificationsRead;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class MarkAllNotificationsReadEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/me/notifications/read-all",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new MarkAllNotificationsReadCommand();
                    await sender.Send(command, ct);
                    return ApiResponse<bool>.Ok(true);
                })
            .WithTags("UserNotifications")
            .RequireAuthorization()
            .WithSummary("Notifications_MarkAllNotificationsRead")
            .WithDisplayName("Mark All Notifications Read API")
            .Produces<ApiResponse<bool>>();
    }
}
