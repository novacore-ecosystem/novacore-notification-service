using NovaCore.Notifications.Application.Features.Dispatches.DTOs;

namespace NovaCore.Notifications.Application.Features.Dispatches.Queries.ListDispatches;

public sealed record ListDispatchesQuery(
    DispatchFilter Filter,
    int Page,
    int PageSize) : IQuery<PaginatedResult<DispatchListItemDto>>;
