namespace NovaCore.Notifications.Application.Features.Channels.Commands.EnableChannel;

public sealed record EnableChannelCommand(
    ChannelType ChannelType,
    Guid? AppId) : ICommand;
