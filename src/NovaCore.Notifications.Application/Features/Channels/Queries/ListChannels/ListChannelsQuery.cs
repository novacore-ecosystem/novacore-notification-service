using NovaCore.Notifications.Application.Features.Channels.DTOs;

namespace NovaCore.Notifications.Application.Features.Channels.Queries.ListChannels;

public sealed record ListChannelsQuery : IQuery<ChannelDto[]>;
