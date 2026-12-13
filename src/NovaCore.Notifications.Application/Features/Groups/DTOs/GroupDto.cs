using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Application.Features.Groups.DTOs;

public sealed record GroupDto(
    Guid Id,
    string Name,
    string Description,
    bool IsEnabled,
    AudienceType AudienceType,
    Guid[] UserIds,
    string[] Roles)
{
    /// <summary>
    /// Maps a group.
    /// </summary>
    /// <param name="group">Group</param>
    /// <returns>The DTO</returns>
    public static GroupDto From(NotificationGroup group)
        => new(
            group.Id,
            group.Name,
            group.Description,
            group.IsEnabled,
            group.AudienceType,
            [.. group.UserIds],
            [.. group.Roles]);
}
