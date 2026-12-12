using NovaCore.Notifications.Domain.Dispatches;

namespace NovaCore.Notifications.Application.Common.Delivery;

public interface IDispatchProcessor
{
    /// <summary>
    /// Makes one attempt on a claimed entry and records the outcome.
    /// </summary>
    /// <param name="dispatch">Entry</param>
    Task ProcessAsync(
        NotificationDispatch dispatch,
        CancellationToken ct = default);
}
