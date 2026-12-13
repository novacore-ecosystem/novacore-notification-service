using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Abstractions.Delivery;

public interface IDispatchExecutor
{
    /// <summary>
    /// Attempts a claimed entry as its tenant, unless a hold covers it.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task ExecuteAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);

    /// <summary>
    /// Attempts a claimed entry as its tenant, even when a hold covers it.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task ForceAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);
}
