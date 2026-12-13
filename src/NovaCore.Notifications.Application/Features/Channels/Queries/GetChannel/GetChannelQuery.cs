using NovaCore.Notifications.Application.Features.Channels.DTOs;

namespace NovaCore.Notifications.Application.Features.Channels.Queries.GetChannel;

public sealed record GetChannelQuery(
    ChannelType ChannelType,
    Guid? AppId) : IQuery<ChannelDto>;
