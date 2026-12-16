using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatchHolds;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class ListDispatchHoldsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/dispatch-holds",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new ListDispatchHoldsQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<DispatchHoldDto[]>.Ok(response);
                })
            .WithTags("Dispatches (Admin)")
            .RequirePermissions(NotificationsPermissions.Dispatch.View)
            .WithSummary("Notifications_ListDispatchHolds")
            .WithDisplayName("List Dispatch Holds API")
            .Produces<ApiResponse<DispatchHoldDto[]>>();
    }
}
