using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Abstractions.Delivery;

public interface IChannelSender
{
    /// <summary>Channel the sender delivers to.</summary>
    ChannelType Channel { get; }

    /// <summary>
    /// Hands one message to the provider; throws when it is not accepted.
    /// </summary>
    /// <param name="dispatch">Message</param>
    /// <param name="settings">Settings of the channel for the current tenant</param>
    Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default);
}
