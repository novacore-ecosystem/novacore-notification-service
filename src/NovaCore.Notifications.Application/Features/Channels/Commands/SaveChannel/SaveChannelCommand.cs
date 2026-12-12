namespace NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

public sealed record SaveChannelCommand(
    ChannelType ChannelType,
    string DisplayName,
    Dictionary<string, string> Settings) : ICommand;
