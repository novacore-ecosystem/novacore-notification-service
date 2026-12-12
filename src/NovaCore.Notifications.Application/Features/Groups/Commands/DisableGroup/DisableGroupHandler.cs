using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.DisableGroup;

public sealed class DisableGroupHandler(
    INotificationGroupWriteService groupWriteService) : ICommandHandler<DisableGroupCommand>
{
    public async Task Handle(
        DisableGroupCommand request,
        CancellationToken ct = default)
    {
        await groupWriteService.DisableAsync(request.Id, ct);
    }
}
