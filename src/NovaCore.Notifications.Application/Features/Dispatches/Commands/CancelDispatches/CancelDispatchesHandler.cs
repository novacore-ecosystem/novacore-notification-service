using Microsoft.Extensions.Options;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Common.Delivery;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CancelDispatches;

public sealed class CancelDispatchesHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext,
    IOptions<DispatchSettings> options) : ICommandHandler<CancelDispatchesCommand, long>
{
    public async Task<long> Handle(
        CancelDispatchesCommand request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);

        return await dispatchStore.CancelAsync(
            filter,
            options.Value.DeadRetention,
            ct);
    }
}
