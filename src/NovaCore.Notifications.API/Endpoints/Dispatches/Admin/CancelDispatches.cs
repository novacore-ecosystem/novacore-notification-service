using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record CancelDispatchesRequest(DispatchFilter? Filter);

public sealed class CancelDispatchesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/dispatches/cancel",
                async (
                    [FromBody] CancelDispatchesRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CancelDispatchesCommand(
                        request.Filter ?? new());
                    var count = await sender.Send(command, ct);
                    return ApiResponse<long>.Ok(count);
                })
            .WithTags("Dispatches (Admin)")
            .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
            .WithSummary("Notifications_CancelDispatches")
            .WithDisplayName("Cancel Dispatches API")
            .Produces<ApiResponse<long>>();
    }
}
