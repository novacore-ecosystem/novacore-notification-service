using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatchSummary;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class GetDispatchSummaryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Dispatch Summary API",
        "",
        "## User story",
        "As a user with the right permission, I can get dispatch summary.",
        "",
        "## Notes",
        "- Requires permission `notification-dispatch:view`.",
        "",
        "## Values",
        "- `channel`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
        "- `status`: `Pending` | `Processing` | `Sent` | `Failed` | `DeadLettered` | `Rejected` | `Paused` | `Cancelled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/dispatches/summary", async (
            [FromQuery] Guid? tenantId,
            [FromQuery] Guid? appId,
            [FromQuery] ChannelType? channel,
            [FromQuery] DispatchStatus? status,
            [FromQuery] string? recipient,
            [FromQuery] string? referenceType,
            [FromQuery] string? referenceId,
            [FromQuery] DateTime? createdFrom,
            [FromQuery] DateTime? createdTo,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new DispatchFilter
            {
                TenantId = tenantId,
                AppId = appId,
                Channel = channel,
                Status = status,
                Recipient = recipient,
                ReferenceType = referenceType,
                ReferenceId = referenceId,
                CreatedFrom = createdFrom,
                CreatedTo = createdTo,
            };
            var query = new GetDispatchSummaryQuery(filter);
            var response = await sender.Send(query, ct);
            return ApiResponse<DispatchSummaryDto[]>.Ok(response);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.View)
        .WithSummary("Notifications_GetDispatchSummary")
        .WithDisplayName("Get Dispatch Summary API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<DispatchSummaryDto[]>>();
    }
}
