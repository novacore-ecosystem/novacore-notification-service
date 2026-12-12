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
        var search = new DispatchSearch(
            tenantContext.TenantId,
            request.Status,
            request.Channel,
            request.Recipient,
            request.Page,
            request.PageSize);

        return await dispatchStore.SearchAsync(search, ct);
    }
}
