using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Features.Channels.DTOs;

namespace NovaCore.Notifications.Application.Features.Channels.Queries.ListChannels;

public sealed class ListChannelsHandler(
    INotificationChannelReadService channelReadService) : IQueryHandler<ListChannelsQuery, ChannelDto[]>
{
    public async Task<ChannelDto[]> Handle(
        ListChannelsQuery request,
        CancellationToken ct = default)
    {
        var channels = await channelReadService.ListAsync(ct);

        var items = channels
            .Select(ChannelDto.From);

        return [.. items];
    }
}
