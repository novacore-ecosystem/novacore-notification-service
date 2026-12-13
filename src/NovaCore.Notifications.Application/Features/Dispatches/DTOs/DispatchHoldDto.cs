using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchHoldDto(
    Guid Id,
    Guid? TenantId,
    Guid? AppId,
    ChannelType? Channel,
    string? ReferenceType,
    string Reason,
    DateTime CreatedAt)
{
    public static DispatchHoldDto From(DispatchHold hold)
        => new(
            hold.Id,
            hold.TenantId,
            hold.AppId,
            hold.Channel,
            hold.ReferenceType,
            hold.Reason,
            hold.CreatedAt);
}
