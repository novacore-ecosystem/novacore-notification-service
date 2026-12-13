using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Application.Features.Channels.DTOs;
using NovaCore.Notifications.Domain.Channels;

namespace NovaCore.Notifications.Application.Features.Channels.Commands.SaveChannel;

public sealed class SaveChannelHandler(
    INotificationChannelReadService channelReadService,
    INotificationChannelWriteService channelWriteService) : ICommandHandler<SaveChannelCommand>
{
    public async Task Handle(
        SaveChannelCommand request,
        CancellationToken ct = default)
    {
        var existing = await channelReadService.FindAsync(
            request.ChannelType,
            request.AppId,
            ct);
        if (existing is null)
        {
            var channel = NotificationChannel.Create(
                request.ChannelType,
                request.AppId,
                request.DisplayName,
                request.Settings);
            await channelWriteService.AddAsync(channel, ct);
            return;
        }

        var settings = KeepMaskedSecrets(request.Settings, existing.Settings);
        await channelWriteService.UpdateSettingsAsync(
            existing.Id,
            request.DisplayName,
            settings,
            ct);
    }

    /// <summary>
    /// Restores a secret that was sent back still masked.
    /// </summary>
    /// <param name="requested">Settings of the request</param>
    /// <param name="stored">Stored settings</param>
    /// <returns>Settings to save</returns>
    private static Dictionary<string, string> KeepMaskedSecrets(
        Dictionary<string, string> requested,
        Dictionary<string, string> stored)
        => requested.ToDictionary(
            x => x.Key,
            x => x.Value == ChannelDto.Mask
                ? stored.GetValueOrDefault(x.Key) ?? string.Empty
                : x.Value);
}
