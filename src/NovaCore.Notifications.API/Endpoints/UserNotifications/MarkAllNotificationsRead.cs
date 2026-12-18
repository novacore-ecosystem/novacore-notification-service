using NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkAllNotificationsRead;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class MarkAllNotificationsReadEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Mark All Notifications Read API",
        "",
        "## User story",
        "As a user with the right permission, I can mark all notifications read.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/me/notifications/read-all", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<bool>>();
    }
}
