namespace NovaCore.Notifications.Application.Common.Templates;

public sealed record TemplateQuery
{
    /// <summary>Template code.</summary>
    public required string Code { get; init; }
    /// <summary>Channel.</summary>
    public required ChannelType Channel { get; init; }
    /// <summary>App whose override wins.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Wanted language.</summary>
    public string? Language { get; init; }
}
