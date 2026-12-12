using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Common.Delivery;

/// <summary>
/// The single place that talks to a channel and turns the result into the next state.
/// </summary>
public sealed class DispatchProcessor(
    IEnumerable<IChannelSender> senders,
    INotificationChannelReadService channelReadService,
    IDispatchStore dispatchStore,
    IOptions<DispatchSettings> options,
    TimeProvider timeProvider,
    IAppLogger<DispatchProcessor> logger) : IDispatchProcessor
{
    public async Task ProcessAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        var settings = options.Value;

        try
        {
            await SendAsync(dispatch, ct);

            dispatch.MarkSent(timeProvider.GetUtcNow().UtcDateTime, settings.SentRetention);
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            dispatch.MarkFailed(
                error.Message,
                timeProvider.GetUtcNow().UtcDateTime,
                settings.ToRetryPolicy(),
                settings.DeadRetention);
            logger.Error(
                error,
                "Dispatch {DispatchId} on {Channel} failed, now {Status}",
                dispatch.Id,
                dispatch.Channel,
                dispatch.Status);
        }

        await dispatchStore.UpdateAsync(dispatch, ct);
    }

    /// <summary>
    /// Sends through the sender of the channel with the tenant's settings.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    private async Task SendAsync(
        NotificationDispatch dispatch,
        CancellationToken ct)
    {
        var sender = senders.FirstOrDefault(x => x.Channel == dispatch.Channel)
            ?? throw new InvalidOperationException($"No sender is registered for {dispatch.Channel}.");

        var channel = await channelReadService.FindAsync(dispatch.Channel, ct);
        if (channel is { IsEnabled: false })
            throw new InvalidOperationException($"Channel {dispatch.Channel} is disabled.");

        var channelSettings = channel?.Settings ?? [];
        await sender.SendAsync(
            dispatch,
            channelSettings,
            ct);
    }
}
