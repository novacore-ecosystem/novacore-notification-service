using NovaCore.Notifications.Application.Features.UserNotifications.DTOs;
using NovaCore.Notifications.Application.Features.UserNotifications.Queries.ListMyNotifications;

namespace NovaCore.Notifications.API.Endpoints.UserNotifications;

public sealed class ListMyNotificationsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/me/notifications",
                async (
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
            .Produces<ApiResponse<CursorPaginatedResult<UserNotificationDto>>>();
    }
}
