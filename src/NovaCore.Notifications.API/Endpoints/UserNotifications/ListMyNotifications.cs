using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Application.Features.UserNotifications.Queries.ListMyNotifications;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class ListMyNotificationsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List My Notifications API",
        "",
        "## User story",
        "As a user with the right permission, I can list my notifications.",
        "",
        "## Notes",
        "- Requires an authenticated caller.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/me/notifications", async (
            [FromQuery] string? cursor,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListMyNotificationsQuery(
                cursor,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<CursorPaginatedResult<UserNotificationDto>>.Ok(response);
        })
        .WithTags("UserNotifications")
        .RequireAuthorization()
        .WithSummary("Notifications_ListMyNotifications")
        .WithDisplayName("List My Notifications API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CursorPaginatedResult<UserNotificationDto>>>();
    }
}
