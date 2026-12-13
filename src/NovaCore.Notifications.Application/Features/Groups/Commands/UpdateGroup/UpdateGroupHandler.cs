using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;
using NovaCore.Notifications.Domain.Groups;
using NovaCore.Notifications.Domain.Groups.Enums;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.UpdateGroup;

public sealed class UpdateGroupHandler(
    INotificationGroupWriteService groupWriteService) : ICommandHandler<UpdateGroupCommand>
{
    public async Task Handle(
        UpdateGroupCommand request,
        CancellationToken ct = default)
    {
        var change = NotificationGroup.Create(
            request.Name,
            request.Description,
            request.AudienceType,
            request.UserIds,
            request.Roles);
        await groupWriteService.UpdateDefinitionAsync(
            request.Id,
            change,
            ct);
    }
}
