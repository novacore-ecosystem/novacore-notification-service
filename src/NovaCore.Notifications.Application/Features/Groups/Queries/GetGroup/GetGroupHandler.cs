using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Application.Features.Groups.DTOs;
using NovaCore.Notifications.Domain.Groups;

namespace NovaCore.Notifications.Application.Features.Groups.Queries.GetGroup;

public sealed class GetGroupHandler(
    INotificationGroupReadService groupReadService) : IQueryHandler<GetGroupQuery, GroupDto>
{
    public async Task<GroupDto> Handle(
        GetGroupQuery request,
        CancellationToken ct = default)
    {
        var group = await groupReadService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(NotificationGroup), request.Id);

        return GroupDto.From(group);
    }
}
