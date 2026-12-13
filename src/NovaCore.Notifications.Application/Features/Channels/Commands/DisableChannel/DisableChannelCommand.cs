namespace NovaCore.Notifications.Application.Features.Channels.Commands.DisableChannel;

public sealed record DisableChannelCommand(
    ChannelType ChannelType,
    Guid? AppId) : ICommand;
