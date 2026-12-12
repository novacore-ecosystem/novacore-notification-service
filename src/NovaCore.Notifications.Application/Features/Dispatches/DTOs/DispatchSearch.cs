namespace NovaCore.Notifications.Application.Features.Dispatches.DTOs;

public sealed record DispatchSearch(
    Guid? TenantId,
    DispatchStatus? Status,
    ChannelType? Channel,
    string? Recipient,
    int Page,
    int PageSize);
