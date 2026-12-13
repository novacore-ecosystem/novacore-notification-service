using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchDetailDto(
    DispatchListItemDto Entry,
    string? Body,
    bool IsSensitive,
    DateTime? ExpiresAt)
{
    /// <summary>
    /// Maps an entry, never exposing a sensitive body.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    /// <returns>The DTO</returns>
    public static DispatchDetailDto From(NotificationDispatch dispatch)
        => new(
            DispatchListItemDto.From(dispatch),
            dispatch.IsSensitive
                ? null
                : dispatch.Body,
            dispatch.IsSensitive,
            dispatch.ExpiresAt);
}
