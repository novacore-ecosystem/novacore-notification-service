using NovaCore.Notifications.Application.Common.Permissions;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;
using NovaCore.Notifications.Domain.Dispatches.Enums;
using NovaCore.Notifications.Domain.Enums;

namespace NovaCore.Notifications.API.Endpoints.Dispatches.Admin;

public sealed class ListDispatchesEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/dispatches",
                async (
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
            .Produces<ApiResponse<PaginatedResult<DispatchListItemDto>>>();
    }
}
