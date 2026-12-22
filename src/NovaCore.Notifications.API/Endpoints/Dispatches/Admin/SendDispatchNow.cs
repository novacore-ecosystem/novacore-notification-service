using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Commands.SendDispatchNow;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class SendDispatchNowEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Send Dispatch Now API",
        "",
        "## User story",
        "As an operator, I send a waiting dispatch immediately instead of waiting for its time.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:manage`.",
        "- Route values: `id`.",
        "- A dispatch whose status does not allow sending returns 409.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/dispatches/{id:guid}/send", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SendDispatchNowCommand(id);
            var response = await sender.Send(command, ct);
            return ApiResponse<DispatchListItemDto>.Ok(response);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.Manage)
        .WithSummary("Notifications_SendDispatchNow")
        .WithDisplayName("Send Dispatch Now API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<DispatchListItemDto>>();
    }
}
