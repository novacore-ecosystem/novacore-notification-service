using NovaCore.Notifications.Application.Abstractions.Persistence.Groups;

namespace NovaCore.Notifications.Application.Features.Groups.Commands.EnableGroup;

public sealed class EnableGroupHandler(
    INotificationGroupWriteService groupWriteService) : ICommandHandler<EnableGroupCommand>
{
    public async Task Handle(
        EnableGroupCommand request,
        CancellationToken ct = default)
    {
        await groupWriteService.EnableAsync(request.Id, ct);
    }
}
