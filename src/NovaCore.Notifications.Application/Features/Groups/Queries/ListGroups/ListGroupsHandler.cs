using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Application.Features.Groups.DTOs;

namespace NovaCore.Notifications.Application.Features.Groups.Queries.ListGroups;

public sealed class ListGroupsHandler(
    INotificationGroupReadService groupReadService) : IQueryHandler<ListGroupsQuery, PaginatedResult<GroupDto>>
{
    public async Task<PaginatedResult<GroupDto>> Handle(
        ListGroupsQuery request,
        CancellationToken ct = default)
    {
        var page = await groupReadService.ListAsync(
            request.Page,
            request.PageSize,
            ct);
        var items = page.Items
            .Select(GroupDto.From)
            .ToList();

        return PaginatedResult<GroupDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
