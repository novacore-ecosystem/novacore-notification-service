using NovaCore.Notifications.Domain.Dispatches.Enums;

namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchFilter
{
    /// <summary>Entry ids.</summary>
    public Guid[]? Ids { get; init; }
    /// <summary>Tenant.</summary>
    public Guid? TenantId { get; init; }
    /// <summary>App.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Channel.</summary>
    public ChannelType? Channel { get; init; }
    /// <summary>State.</summary>
    public DispatchStatus? Status { get; init; }
    /// <summary>Exact recipient.</summary>
    public string? Recipient { get; init; }
    /// <summary>Cause.</summary>
    public string? ReferenceType { get; init; }
    /// <summary>Id of the cause.</summary>
    public string? ReferenceId { get; init; }
    /// <summary>Earliest creation moment.</summary>
    public DateTime? CreatedFrom { get; init; }
    /// <summary>Latest creation moment.</summary>
    public DateTime? CreatedTo { get; init; }

    /// <summary>
    /// Keeps the filter inside a tenant.
    /// </summary>
    /// <param name="tenantId">Current tenant, or null for the host</param>
    /// <returns>The filter, forced to the tenant when there is one</returns>
    public DispatchFilter LimitTo(Guid? tenantId)
        => tenantId is null
            ? this
            : this with { TenantId = tenantId };

    /// <summary>
    /// Checks whether anything narrows the filter down.
    /// </summary>
    /// <returns>True when at least one criterion is given</returns>
    public bool HasCriteria()
        => this != new DispatchFilter();
}
