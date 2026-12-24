using NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record CancelDispatchesRequest(DispatchFilter? Filter);

public sealed class CancelDispatchesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Cancel Dispatches API",
        "",
        "## User story",
        "As an operator, I cancel pending dispatches that match a filter.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:manage`.",
        "- The filter must narrow something (ids, tenant, app, channel, reference or time range); an empty filter is rejected.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/dispatches/cancel", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<long>>();
    }
}
