using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.SendDispatchNow;

namespace NovaCore.Notifications.API.Endpoints.Dispatches;

public sealed class SendDispatchNowEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/dispatches/{id:guid}/send", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendDispatchNowCommand(id);
            var response = await sender.Send(command, ct);
            return ApiResponse<DispatchListItemDto>.Ok(response);
        })
        .WithTags("Dispatches")
        .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
        .WithSummary("Notifications_SendDispatchNow")
        .WithDisplayName("Send Dispatch Now API")
        .Produces<ApiResponse<DispatchListItemDto>>();
    }
}
