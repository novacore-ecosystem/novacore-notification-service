namespace NovaCore.Notifications.Application.Common.Delivery;

public sealed record DispatchRequest
{
    /// <summary>Channel to send through.</summary>
    public required ChannelType Channel { get; init; }
    /// <summary>App the message belongs to.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Address or user id to reach.</summary>
    public required string Recipient { get; init; }
    /// <summary>Subject or title.</summary>
    public required string Subject { get; init; }
    /// <summary>Rendered body.</summary>
    public required string Body { get; init; }
    /// <summary>What caused the message.</summary>
    public required string ReferenceType { get; init; }
    /// <summary>Id of what caused the message.</summary>
    public required string ReferenceId { get; init; }
    /// <summary>Key that makes a repeated request a no-op.</summary>
    public string? DedupKey { get; init; }
    /// <summary>Whether the body must not be kept after sending.</summary>
    public bool IsSensitive { get; init; }
    /// <summary>Whether the recipient limit applies.</summary>
    public bool IsRateLimited { get; init; } = true;
}
