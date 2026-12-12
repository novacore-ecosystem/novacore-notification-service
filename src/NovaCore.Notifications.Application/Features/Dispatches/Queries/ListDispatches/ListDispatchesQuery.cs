using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;

public sealed record ListDispatchesQuery(
    DispatchStatus? Status,
    ChannelType? Channel,
    string? Recipient,
    int Page,
    int PageSize) : IQuery<PaginatedResult<DispatchListItemDto>>;
