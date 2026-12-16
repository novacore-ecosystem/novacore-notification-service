using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Application.Abstractions.Realtime;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Pushes a message that is not kept in the notification center
/// </summary>
public sealed class SignalRChannelSender(
    IRealtimeNotifier notifier) : IChannelSender
{
    public ChannelType Channel => ChannelType.SignalR;

    public async Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        if (!Guid.TryParse(dispatch.Recipient, out var userId))
            throw new InvalidOperationException("A live message needs a user id as recipient.");

        var payload = new
        {
            dispatch.Subject,
            dispatch.Body,
        };
        await notifier.ToUserAsync(
            userId,
            "ReceiveMessage",
            payload,
            ct);
    }
}
