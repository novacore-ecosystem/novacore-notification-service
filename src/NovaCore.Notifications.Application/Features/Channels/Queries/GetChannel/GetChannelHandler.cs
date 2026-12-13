using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.Queries.GetChannel;

public sealed class GetChannelHandler(
    INotificationChannelReadService channelReadService) : IQueryHandler<GetChannelQuery, ChannelDto>
{
    public async Task<ChannelDto> Handle(
        GetChannelQuery request,
        CancellationToken ct = default)
    {
        var channel = await channelReadService.FindAsync(
                request.ChannelType,
                request.AppId,
                ct)
            ?? throw new NotFoundException(nameof(NotificationChannel), request.ChannelType);

        return ChannelDto.From(channel);
    }
}
