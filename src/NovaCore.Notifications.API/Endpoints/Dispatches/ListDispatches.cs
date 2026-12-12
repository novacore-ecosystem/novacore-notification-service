using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Dispatches;

public sealed class ListDispatchesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/dispatches", async (
            [FromQuery] DispatchStatus? status,
            [FromQuery] ChannelType? channel,
            [FromQuery] string? recipient,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListDispatchesQuery(
                status,
                channel,
                recipient,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<DispatchListItemDto>>.Ok(response);
        })
        .WithTags("Dispatches")
        .RequirePermissions(NotificationsPermissions.Dispatch.View)
        .WithSummary("Notifications_ListDispatches")
        .WithDisplayName("List Dispatches API")
        .Produces<ApiResponse<PaginatedResult<DispatchListItemDto>>>();
    }
}
