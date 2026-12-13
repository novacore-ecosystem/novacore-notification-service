using Microsoft.Extensions.Options;
using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Tenancy;
using NovaCore.Notifications.Application.Common.Delivery;
using NovaCore.Notifications.Application.Features.Dispatches.DTOs;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.Commands.SendDispatchNow;

public sealed class SendDispatchNowHandler(
    IDispatchStore dispatchStore,
    IDispatchExecutor executor,
    ITenantContext tenantContext,
    IOptions<DispatchSettings> options) : ICommandHandler<SendDispatchNowCommand, DispatchListItemDto>
{
    public async Task<DispatchListItemDto> Handle(
        SendDispatchNowCommand request,
        CancellationToken ct = default)
    {
        var existing = await dispatchStore.FindAsync(
            request.Id,
            tenantContext.TenantId,
            ct)
            ?? throw new NotFoundException(nameof(NotificationDispatch), request.Id);

        // Claimed first, so the retry worker cannot send it at the same time
        var dispatch = await dispatchStore.ClaimAsync(
            existing.Id,
            tenantContext.TenantId,
            options.Value.Lease,
            ct)
            ?? throw new ConflictException($"A dispatch in {existing.Status} status cannot be sent.");

        await executor.ForceAsync(dispatch, ct);

        return DispatchListItemDto.From(dispatch);
    }
}
