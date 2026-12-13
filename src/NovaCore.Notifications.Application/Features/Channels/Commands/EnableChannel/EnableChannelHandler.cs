using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.Commands.EnableChannel;

public sealed class EnableChannelHandler(
    INotificationChannelReadService channelReadService,
    INotificationChannelWriteService channelWriteService) : ICommandHandler<EnableChannelCommand>
{
    public async Task Handle(
        EnableChannelCommand request,
        CancellationToken ct = default)
    {
        var channel = await channelReadService.FindAsync(
                request.ChannelType,
                request.AppId,
                ct)
            ?? throw new NotFoundException(nameof(NotificationChannel), request.ChannelType);

        await channelWriteService.EnableAsync(channel.Id, ct);
    }
}
