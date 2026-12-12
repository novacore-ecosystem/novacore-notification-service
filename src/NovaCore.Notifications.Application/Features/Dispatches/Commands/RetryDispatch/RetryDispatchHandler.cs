using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.RetryDispatch;

public sealed class RetryDispatchHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<RetryDispatchCommand>
{
    public async Task Handle(
        RetryDispatchCommand request,
        CancellationToken ct = default)
    {
        var dispatch = await dispatchStore.FindAsync(
            request.Id,
            tenantContext.TenantId,
            ct)
            ?? throw new NotFoundException(nameof(NotificationDispatch), request.Id);

        dispatch.Requeue(timeProvider.GetUtcNow().UtcDateTime);
        await dispatchStore.UpdateAsync(dispatch, ct);
    }
}
