using NovaCore.Notifications.Domain.Dispatches;
using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchListItemDto(
    Guid Id,
    Guid? TenantId,
    Guid? AppId,
    ChannelType Channel,
    string Recipient,
    string Subject,
    string ReferenceType,
    string ReferenceId,
    DispatchStatus Status,
    int Attempts,
    string? LastError,
    string? PauseReason,
    DateTime CreatedAt,
    DateTime? SentAt,
    DateTime? NextAttemptAt)
{
    /// <summary>
    /// Maps an entry without its body.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    /// <returns>The DTO</returns>
    public static DispatchListItemDto From(NotificationDispatch dispatch)
        => new(
            dispatch.Id,
            dispatch.TenantId,
            dispatch.AppId,
            dispatch.Channel,
            dispatch.Recipient,
            dispatch.Subject,
            dispatch.ReferenceType,
            dispatch.ReferenceId,
            dispatch.Status,
            dispatch.Attempts,
            dispatch.LastError,
            dispatch.PauseReason,
            dispatch.CreatedAt,
            dispatch.SentAt,
            dispatch.NextAttemptAt);
}
