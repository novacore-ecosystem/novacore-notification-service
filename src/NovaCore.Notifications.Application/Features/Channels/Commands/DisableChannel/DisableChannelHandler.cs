using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.Commands.DisableChannel;

public sealed class DisableChannelHandler(
    INotificationChannelReadService channelReadService,
    INotificationChannelWriteService channelWriteService) : ICommandHandler<DisableChannelCommand>
{
    public async Task Handle(
        DisableChannelCommand request,
        CancellationToken ct = default)
    {
        var channel = await channelReadService.FindAsync(
                request.ChannelType,
                request.AppId,
                ct)
            ?? throw new NotFoundException(nameof(NotificationChannel), request.ChannelType);

        await channelWriteService.DisableAsync(channel.Id, ct);
    }
}
