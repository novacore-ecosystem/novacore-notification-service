using NovaCore.Notifications.Application.Features.UserNotifications.Commands.MarkNotificationRead;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class MarkNotificationReadEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/me/notifications/{id:guid}/read",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new MarkNotificationReadCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("UserNotifications")
            .RequireAuthorization()
            .WithSummary("Notifications_MarkNotificationRead")
            .WithDisplayName("Mark Notification Read API")
            .Produces<ApiResponse<Guid>>();
    }
}
