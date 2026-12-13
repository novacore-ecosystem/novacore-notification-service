using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.ResumeDispatches;

public sealed class ResumeDispatchesHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext) : ICommandHandler<ResumeDispatchesCommand, long>
{
    public async Task<long> Handle(
        ResumeDispatchesCommand request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);

        return await dispatchStore.ResumeAsync(filter, ct);
    }
}
