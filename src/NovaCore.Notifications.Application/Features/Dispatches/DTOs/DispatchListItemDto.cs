using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchListItemDto(
    Guid Id,
    ChannelType Channel,
    string Recipient,
    string Subject,
    string ReferenceType,
    string ReferenceId,
    DispatchStatus Status,
    int Attempts,
    string? LastError,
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
            dispatch.Channel,
            dispatch.Recipient,
            dispatch.Subject,
            dispatch.ReferenceType,
            dispatch.ReferenceId,
            dispatch.Status,
            dispatch.Attempts,
            dispatch.LastError,
            dispatch.CreatedAt,
            dispatch.SentAt,
            dispatch.NextAttemptAt);
}
