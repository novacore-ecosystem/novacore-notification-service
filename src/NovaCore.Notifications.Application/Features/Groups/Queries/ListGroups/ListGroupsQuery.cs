using NovaCore.Notifications.Application.Features.Groups.DTOs;

namespace NovaCore.Notifications.Application.Features.Groups.Queries.ListGroups;

public sealed record ListGroupsQuery(
    int Page,
    int PageSize) : IQuery<PaginatedResult<GroupDto>>;
