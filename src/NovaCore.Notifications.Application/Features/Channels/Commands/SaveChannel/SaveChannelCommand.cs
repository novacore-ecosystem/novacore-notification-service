namespace NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

public sealed record SaveChannelCommand(
    ChannelType ChannelType,
    Guid? AppId,
    string DisplayName,
    Dictionary<string, string> Settings) : ICommand;
