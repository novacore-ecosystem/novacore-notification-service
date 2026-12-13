using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatchSummary;

public sealed class GetDispatchSummaryHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext) : IQueryHandler<GetDispatchSummaryQuery, DispatchSummaryDto[]>
{
    public async Task<DispatchSummaryDto[]> Handle(
        GetDispatchSummaryQuery request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);
        var counts = await dispatchStore.SummarizeAsync(filter, ct);

        return [.. counts];
    }
}
