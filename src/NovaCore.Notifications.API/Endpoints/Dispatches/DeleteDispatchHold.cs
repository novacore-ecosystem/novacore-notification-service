using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.DeleteDispatchHold;

namespace NovaCore.Notifications.API.Endpoints.Dispatches;

public sealed class DeleteDispatchHoldEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/dispatch-holds/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteDispatchHoldCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Dispatches")
        .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
        .WithSummary("Notifications_DeleteDispatchHold")
        .WithDisplayName("Delete Dispatch Hold API")
        .Produces<ApiResponse<Guid>>();
    }
}
