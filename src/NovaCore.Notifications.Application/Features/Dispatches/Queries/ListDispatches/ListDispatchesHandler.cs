using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;

public sealed class ListDispatchesHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext) : IQueryHandler<ListDispatchesQuery, PaginatedResult<DispatchListItemDto>>
{
    public async Task<PaginatedResult<DispatchListItemDto>> Handle(
        ListDispatchesQuery request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);

        return await dispatchStore.SearchAsync(
            filter,
            request.Page,
            request.PageSize,
            ct);
    }
}
