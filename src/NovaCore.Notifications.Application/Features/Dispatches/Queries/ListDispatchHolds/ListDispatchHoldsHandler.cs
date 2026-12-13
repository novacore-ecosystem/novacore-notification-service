using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatchHolds;

public sealed class ListDispatchHoldsHandler(
    IDispatchHoldStore holdStore,
    ITenantContext tenantContext) : IQueryHandler<ListDispatchHoldsQuery, DispatchHoldDto[]>
{
    public async Task<DispatchHoldDto[]> Handle(
        ListDispatchHoldsQuery request,
        CancellationToken ct = default)
    {
        var holds = await holdStore.ListAsync(ct);

        // A tenant also sees the holds on everyone, since they stop its messages too
        var tenantId = tenantContext.TenantId;
        var items = holds
            .Where(x => tenantId is null || x.TenantId is null || x.TenantId == tenantId)
            .Select(DispatchHoldDto.From);

        return [.. items];
    }
}
