using NovaCore.BuildingBlock.SharedKernel.Documents;

namespace NovaCore.Notifications.Domain.Dispatches;

/// <summary>
/// Rule that keeps matching messages from being sent while someone looks into them.
/// </summary>
/// <remarks>
/// An empty criterion matches everything, so a hold without criteria stops all sending.
/// </remarks>
public sealed class DispatchHold : Document
{
    /// <summary>Longest accepted reason.</summary>
    public const int MaxReasonLength = 500;

    /// <summary>Hold id.</summary>
    public Guid Id { get; private set; }
    /// <summary>Tenant it applies to, or null for every tenant.</summary>
    public Guid? TenantId { get; private set; }
    /// <summary>App it applies to, or null for every app.</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Channel it applies to, or null for every channel.</summary>
    public ChannelType? Channel { get; private set; }
    /// <summary>Cause it applies to, or null for every cause.</summary>
    public string? ReferenceType { get; private set; }
    /// <summary>Why sending is held.</summary>
    public string Reason { get; private set; } = string.Empty;
    /// <summary>Creation moment.</summary>
    public DateTime CreatedAt { get; private set; }

    private DispatchHold()
    {
    }

    /// <summary>
    /// Creates a hold.
    /// </summary>
    /// <param name="tenantId">Tenant, or null for every tenant</param>
    /// <param name="appId">App, or null for every app</param>
    /// <param name="channel">Channel, or null for every channel</param>
    /// <param name="referenceType">Cause, or null for every cause</param>
    /// <param name="reason">Why sending is held</param>
    /// <param name="now">Current time in UTC</param>
    /// <returns>The hold</returns>
    public static DispatchHold Create(
        Guid? tenantId,
        Guid? appId,
        ChannelType? channel,
        string? referenceType,
        string reason,
        DateTime now)
        => new()
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            Channel = channel,
            ReferenceType = string.IsNullOrWhiteSpace(referenceType) ? null : referenceType.Trim(),
            Reason = Guard.Required(
                reason,
                MaxReasonLength,
                "Reason"),
            CreatedAt = now,
        };

    /// <summary>
    /// Checks whether an entry falls under the hold.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    /// <returns>True when every given criterion matches</returns>
    public bool Matches(NotificationDispatch dispatch)
        => (TenantId is null || TenantId == dispatch.TenantId)
            && (AppId is null || AppId == dispatch.AppId)
            && (Channel is null || Channel == dispatch.Channel)
            && (ReferenceType is null || string.Equals(ReferenceType, dispatch.ReferenceType, StringComparison.OrdinalIgnoreCase));
}
