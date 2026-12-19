using Microsoft.Extensions.Options;

using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Persistence.Channels;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Common.Delivery;

/// <summary>
/// The single place that talks to a channel and turns the result into the next state
/// </summary>
public sealed class DispatchProcessor(
    IEnumerable<IChannelSender> senders,
    INotificationChannelReadService channelReadService,
    IDispatchStore dispatchStore,
    IDispatchHoldStore holdStore,
    IOptions<DispatchSettings> options,
    TimeProvider timeProvider,
    IAppLogger<DispatchProcessor> logger) : IDispatchProcessor
{
    public async Task ProcessAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        var holds = await holdStore.ListAsync(ct);
        var hold = holds.FirstOrDefault(x => x.Matches(dispatch));
        if (hold is not null)
        {
            dispatch.Pause($"Held: {hold.Reason}");
            await dispatchStore.UpdateAsync(dispatch, ct);
            return;
        }

        await ForceAsync(dispatch, ct);
    }

    public async Task ForceAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default)
    {
        var settings = options.Value;

        var sender = senders.FirstOrDefault(x => x.Channel == dispatch.Channel);
        if (sender is null)
        {
            dispatch.Reject(
                $"Channel {dispatch.Channel} is not supported.",
                timeProvider.GetUtcNow().UtcDateTime,
                settings.DeadRetention);
            await dispatchStore.UpdateAsync(dispatch, ct);
            return;
        }

        try
        {
            var channel = await channelReadService.FindForSendingAsync(
                dispatch.Channel,
                dispatch.AppId,
                ct);
            if (channel is { IsEnabled: false })
            {
                dispatch.Reject(
                    $"Channel {dispatch.Channel} is disabled.",
                    timeProvider.GetUtcNow().UtcDateTime,
                    settings.DeadRetention);
            }
            else
            {
                await sender.SendAsync(
                    dispatch,
                    channel?.Settings ?? [],
                    ct);
                dispatch.MarkSent(
                    timeProvider.GetUtcNow().UtcDateTime,
                    settings.SentRetention);
            }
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
}
