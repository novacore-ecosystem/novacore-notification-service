using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.CreateGroup;

public sealed class CreateGroupHandler(
    INotificationGroupWriteService groupWriteService) : ICommandHandler<CreateGroupCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateGroupCommand request,
        CancellationToken ct = default)
    {
        var group = NotificationGroup.Create(
            request.Name,
            request.Description,
            request.AudienceType,
            request.UserIds,
            request.Roles);
        await groupWriteService.AddAsync(group, ct);

        return group.Id;
    }
}
