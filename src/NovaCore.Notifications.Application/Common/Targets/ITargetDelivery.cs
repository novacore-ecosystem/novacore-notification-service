namespace NovaCore.Notifications.Application.Common.Targets;

public interface ITargetDelivery
{
    /// <summary>
    /// Sends every enabled target to one recipient, skipping those that cannot reach them.
    /// </summary>
    /// <param name="delivery">What to send and to whom</param>
    Task DeliverAsync(
        TargetedDelivery delivery,
        CancellationToken ct = default);
}
