using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Domain.Groups;

public sealed class NotificationGroup : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Longest name.</summary>
    public const int MaxNameLength = 200;
    /// <summary>Longest description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>Name shown to operators.</summary>
    public string Name { get; private set; } = string.Empty;
    /// <summary>What the group is for.</summary>
    public string Description { get; private set; } = string.Empty;
    /// <summary>Whether campaigns may use the group.</summary>
    public bool IsEnabled { get; private set; }
    /// <summary>How the members are chosen.</summary>
    public AudienceType AudienceType { get; private set; }
    /// <summary>Members of a listed audience.</summary>
    public List<Guid> UserIds { get; private set; } = [];
    /// <summary>Roles of a role audience.</summary>
    public List<string> Roles { get; private set; } = [];

    private NotificationGroup()
    {
    }

    #region Definition

    // Name and audience of the group.

    /// <summary>
    /// Creates an enabled group.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="audienceType">Audience type</param>
    /// <param name="userIds">Listed users</param>
    /// <param name="roles">Roles</param>
    /// <returns>The group</returns>
    public static NotificationGroup Create(
        string name,
        string? description,
        AudienceType audienceType,
        IEnumerable<Guid>? userIds,
        IEnumerable<string>? roles)
    {
        var group = new NotificationGroup
        {
            Id = Guid.CreateVersion7(),
            IsEnabled = true,
        };
        group.Update(
            name,
            description,
            audienceType,
            userIds,
            roles);

        return group;
    }

    /// <summary>
    /// Replaces the name and audience.
    /// </summary>
    /// <param name="name">Name</param>
    /// <param name="description">Description</param>
    /// <param name="audienceType">Audience type</param>
    /// <param name="userIds">Listed users</param>
    /// <param name="roles">Roles</param>
    public void Update(
        string name,
        string? description,
        AudienceType audienceType,
        IEnumerable<Guid>? userIds,
        IEnumerable<string>? roles)
    {
        List<Guid> ids = audienceType == AudienceType.SpecificUsers
            ? [.. (userIds ?? []).Distinct()]
            : [];
        List<string> roleList = audienceType == AudienceType.Roles
            ? NormalizeRoles(roles)
            : [];

        if (audienceType == AudienceType.SpecificUsers && ids.Count == 0)
            throw ExceptionFactory.EmptyCollection("List at least one user.");

        if (audienceType == AudienceType.Roles && roleList.Count == 0)
            throw ExceptionFactory.EmptyCollection("List at least one role.");

        Name = Guard.Required(
            name,
            MaxNameLength,
            "Name");
        Description = description?.Trim() ?? string.Empty;
        AudienceType = audienceType;
        UserIds = ids;
        Roles = roleList;
    }

    /// <summary>
    /// Trims the roles and drops blanks and repeats.
    /// </summary>
    /// <param name="roles">Roles</param>
    /// <returns>The clean list</returns>
    private static List<string> NormalizeRoles(IEnumerable<string>? roles)
        => (roles ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct()
            .ToList();

    #endregion

    #region Availability

    // Switching the group on and off.

    /// <summary>
    /// Allows campaigns to use the group.
    /// </summary>
    public void Enable()
    {
        IsEnabled = true;
    }

    /// <summary>
    /// Keeps campaigns from using the group.
    /// </summary>
    public void Disable()
    {
        IsEnabled = false;
    }

    #endregion
}
