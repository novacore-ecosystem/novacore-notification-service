namespace NovaCore.Notifications.Application.Common.Delivery;

public interface INotificationDispatcher
{
    /// <summary>
    /// Journals a message and sends it at once; a failure is retried later.
    /// </summary>
    /// <param name="request">Message</param>
    Task DispatchAsync(
        DispatchRequest request,
        CancellationToken ct = default);
}
