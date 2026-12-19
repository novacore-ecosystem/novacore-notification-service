using NovaCore.Notifications.Application.Features.UserNotifications.Commands.ArchiveNotification;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class ArchiveNotificationEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Archive Notification API",
        "",
        "## User story",
        "As a user, I archive one of my notifications.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/me/notifications/{id:guid}/archive", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ArchiveNotificationCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("UserNotifications")
        .RequireAuthorization()
        .WithSummary("Notifications_ArchiveNotification")
        .WithDisplayName("Archive Notification API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
