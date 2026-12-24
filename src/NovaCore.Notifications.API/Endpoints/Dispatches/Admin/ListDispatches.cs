using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class ListDispatchesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Dispatches API",
        "",
        "## User story",
        "As an operator, I search dispatches by status, channel, tenant, app, recipient, reference and created time.",
        "",
        "## Notes",
        "- Requires permission `notification-service:dispatches:view`.",
        "- `createdFrom` and `createdTo` are UTC date-times. `page` starts at 1.",
        "",
        "## Values",
        "- `channel`: `InApp` | `Email` | `Telegram` | `Facebook` | `Zalo` | `Push` | `SignalR`",
        "- `status`: `Pending` | `Processing` | `Sent` | `Failed` | `DeadLettered` | `Rejected` | `Paused` | `Cancelled`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/dispatches", async (
            [FromQuery] Guid? tenantId,
            [FromQuery] Guid? appId,
            [FromQuery] ChannelType? channel,
            [FromQuery] DispatchStatus? status,
            [FromQuery] string? recipient,
            [FromQuery] string? referenceType,
            [FromQuery] string? referenceId,
            [FromQuery] DateTime? createdFrom,
            [FromQuery] DateTime? createdTo,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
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
            var query = new ListDispatchesQuery(
                filter,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<DispatchListItemDto>>.Ok(response);
        })
        .WithTags("Dispatches (Admin)")
        .RequirePermissions(NotificationsPermissions.Dispatch.View)
        .WithSummary("Notifications_ListDispatches")
        .WithDisplayName("List Dispatches API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<DispatchListItemDto>>>();
    }
}
