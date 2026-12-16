using NovaCore.Notifications.Application.Features.Dispatches.Commands.CreateDispatchHold;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed record CreateDispatchHoldRequest(
    Guid? TenantId,
    Guid? AppId,
    ChannelType? Channel,
    string? ReferenceType,
    string Reason);

public sealed class CreateDispatchHoldEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/dispatch-holds",
                async (
                    [FromBody] CreateDispatchHoldRequest request,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new CreateDispatchHoldCommand(
                        request.TenantId,
                        request.AppId,
                        request.Channel,
                        request.ReferenceType,
                        request.Reason);
                    var id = await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Dispatches (Admin)")
            .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
            .WithSummary("Notifications_CreateDispatchHold")
            .WithDisplayName("Create Dispatch Hold API")
            .Produces<ApiResponse<Guid>>();
    }
}
