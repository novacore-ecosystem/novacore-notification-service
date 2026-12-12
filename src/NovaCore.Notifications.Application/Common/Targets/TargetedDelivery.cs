namespace NovaCore.Notifications.Application.Common.Targets;

public sealed record TargetedDelivery
{
    /// <summary>Channels and templates to use.</summary>
    public required IReadOnlyList<NotificationTarget> Targets { get; init; }
    /// <summary>Recipient user, when known.</summary>
    public Guid? UserId { get; init; }
    /// <summary>Recipient address, when known.</summary>
    public string? Email { get; init; }
    /// <summary>Recipient language.</summary>
    public string? Language { get; init; }
    /// <summary>Values of the placeholders.</summary>
    public required IReadOnlyDictionary<string, string> Variables { get; init; }
    /// <summary>What caused the messages.</summary>
    public required string ReferenceType { get; init; }
    /// <summary>Id of what caused the messages.</summary>
    public required string ReferenceId { get; init; }
    /// <summary>Start of the key that makes a repeat a no-op.</summary>
    public required string DedupPrefix { get; init; }
    /// <summary>Campaign that sends.</summary>
    public Guid? CampaignId { get; init; }
    /// <summary>Whether the recipient limit applies.</summary>
    public bool IsRateLimited { get; init; } = true;
}
