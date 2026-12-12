using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.GetDispatch;

public sealed class GetDispatchHandler(
    IDispatchStore dispatchStore,
    ITenantContext tenantContext) : IQueryHandler<GetDispatchQuery, DispatchListItemDto>
{
    public async Task<DispatchListItemDto> Handle(
        GetDispatchQuery request,
        CancellationToken ct = default)
    {
        var dispatch = await dispatchStore.FindAsync(
            request.Id,
            tenantContext.TenantId,
            ct)
            ?? throw new NotFoundException(nameof(NotificationDispatch), request.Id);

        return DispatchListItemDto.From(dispatch);
    }
}
