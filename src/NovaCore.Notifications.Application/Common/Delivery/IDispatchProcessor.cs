using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Common.Delivery;

public interface IDispatchProcessor
{
    /// <summary>
    /// Makes one attempt on a claimed entry, or pauses it when a hold covers it.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task ProcessAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);

    /// <summary>
    /// Makes one attempt even when a hold covers the entry.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task ForceAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);
}
