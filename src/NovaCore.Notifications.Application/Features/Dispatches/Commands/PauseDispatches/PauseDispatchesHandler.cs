using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.PauseDispatches;

public sealed class PauseDispatchesHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext) : ICommandHandler<PauseDispatchesCommand, long>
{
    public async Task<long> Handle(
        PauseDispatchesCommand request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);

        return await dispatchStore.PauseAsync(
            filter,
            request.Reason,
            ct);
    }
}
