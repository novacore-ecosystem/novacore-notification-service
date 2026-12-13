namespace NovaCore.Notifications.Domain.Groups.Enums;

/// <summary>
/// Who a group reaches.
/// </summary>
public enum AudienceType
{
    /// <summary>Every known recipient.</summary>
    All = 1,
    /// <summary>Recipients holding one of the roles.</summary>
    Roles = 2,
    /// <summary>Listed users.</summary>
    SpecificUsers = 3,
}
