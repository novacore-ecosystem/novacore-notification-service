using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.CreateDispatchHold;

public sealed class CreateDispatchHoldHandler(
    IDispatchHoldStore holdStore,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<CreateDispatchHoldCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateDispatchHoldCommand request,
        CancellationToken ct = default)
    {
        var hold = DispatchHold.Create(
            tenantContext.TenantId ?? request.TenantId,
            request.AppId,
            request.Channel,
            request.ReferenceType,
            request.Reason,
            timeProvider.GetUtcNow().UtcDateTime);
        await holdStore.AddAsync(hold, ct);

        return hold.Id;
    }
}
