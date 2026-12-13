using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.DeleteDispatchHold;

public sealed class DeleteDispatchHoldHandler(
    IDispatchHoldStore holdStore,
    ITenantContext tenantContext) : ICommandHandler<DeleteDispatchHoldCommand>
{
    public async Task Handle(
        DeleteDispatchHoldCommand request,
        CancellationToken ct = default)
    {
        var isDeleted = await holdStore.DeleteAsync(
            request.Id,
            tenantContext.TenantId,
            ct);
        if (!isDeleted)
            throw new NotFoundException(nameof(DispatchHold), request.Id);
    }
}
