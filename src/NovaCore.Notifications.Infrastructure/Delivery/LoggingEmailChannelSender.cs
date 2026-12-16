using NovaCore.Notifications.Application.Abstractions.Delivery;
using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Infrastructure.Delivery;

/// <summary>
/// Stands in for the mail provider while mail is switched off
/// </summary>
public sealed class LoggingEmailChannelSender(
    IAppLogger<LoggingEmailChannelSender> logger) : IChannelSender
{
    public ChannelType Channel => ChannelType.Email;

    public Task SendAsync(
        NotificationDispatch dispatch,
        IReadOnlyDictionary<string, string> settings,
        CancellationToken ct = default)
    {
        logger.Information(
            "Mail is disabled, not sent: dispatch {DispatchId} to {Recipient}",
            dispatch.Id,
            dispatch.Recipient);

        return Task.CompletedTask;
    }
}
